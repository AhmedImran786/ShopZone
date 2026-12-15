using System;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Models.ViewModels;

namespace ShopZone.Web.Controllers
{
    [Authorize]
    public class SellerController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        private Seller GetCurrentSeller()
        {
            string userId = User.Identity.GetUserId();
            var seller = _db.Sellers
                .Include(s => s.Warehouses)
                .FirstOrDefault(s => s.UserId == userId && !s.IsDeleted);

            if (seller == null && (User.IsInRole("Admin") || User.IsInRole("SuperAdmin")))
            {
                seller = _db.Sellers
                    .Include(s => s.Warehouses)
                    .FirstOrDefault(s => s.IsPlatformOwned && !s.IsDeleted);
            }
            return seller;
        }

        // GET: /Seller/Register
        public ActionResult Register()
        {
            var existing = GetCurrentSeller();
            if (existing != null)
            {
                return RedirectToAction("Index");
            }

            var userId = User.Identity.GetUserId();
            var user = _db.Users.FirstOrDefault(u => u.Id == userId);

            return View(new SellerRegistrationViewModel
            {
                ContactEmail = user != null ? user.Email : string.Empty,
                ContactPhone = user != null ? user.PhoneNumber : string.Empty
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(SellerRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string userId = User.Identity.GetUserId();
            if (_db.Sellers.Any(s => s.UserId == userId && !s.IsDeleted))
            {
                return RedirectToAction("Index");
            }

            string baseSlug = Regex.Replace(model.StoreName.Trim().ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
            if (string.IsNullOrEmpty(baseSlug)) baseSlug = "store";
            string slug = $"{baseSlug}-{new Random().Next(100, 999)}";

            var seller = new Seller
            {
                UserId = userId,
                StoreName = model.StoreName.Trim(),
                StoreSlug = slug,
                LegalBusinessName = model.LegalBusinessName.Trim(),
                TaxRegistrationNumber = model.TaxRegistrationNumber != null ? model.TaxRegistrationNumber.Trim() : null,
                ContactEmail = model.ContactEmail.Trim(),
                ContactPhone = model.ContactPhone.Trim(),
                BusinessAddress = model.BusinessAddress.Trim(),
                City = model.City.Trim(),
                Province = model.Province.Trim(),
                StoreDescription = model.StoreDescription != null ? model.StoreDescription.Trim() : null,
                BankName = model.BankName != null ? model.BankName.Trim() : null,
                AccountTitle = model.AccountTitle != null ? model.AccountTitle.Trim() : null,
                AccountNumber = model.AccountNumber != null ? model.AccountNumber.Trim() : null,
                Iban = model.Iban != null ? model.Iban.Trim() : null,
                ApprovalStatus = SellerApprovalStatus.Pending
            };

            _db.Sellers.Add(seller);
            _db.SaveChanges();

            _db.Warehouses.Add(new Warehouse
            {
                Name = $"{seller.StoreName} Main Warehouse",
                Code = $"WH-{seller.Id:D3}-01",
                SellerId = seller.Id,
                Address = seller.BusinessAddress,
                City = seller.City,
                Province = seller.Province,
                ContactPhone = seller.ContactPhone,
                IsActive = true
            });
            _db.SaveChanges();

            var userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            if (userManager != null && !userManager.IsInRole(userId, "Seller"))
            {
                userManager.AddToRole(userId, "Seller");
            }

            TempData["SuccessMessage"] = "Seller application submitted! Your store is currently pending Admin approval.";
            return RedirectToAction("Index");
        }

        // GET: /Seller
        public ActionResult Index()
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var offers = _db.SellerOffers
                .Include(o => o.InventoryItems)
                .Where(o => o.SellerId == seller.Id && !o.IsDeleted)
                .ToList();

            var shipments = _db.Shipments
                .Include(s => s.Order)
                .Include(s => s.Items)
                .Where(s => s.SellerId == seller.Id && !s.IsDeleted)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            var orderItems = _db.OrderItems
                .Where(oi => oi.SellerId == seller.Id && !oi.IsDeleted && oi.ItemStatus != OrderStatus.Cancelled)
                .ToList();

            var ledgerCredits = _db.FinancialLedgerEntries
                .Where(l => l.SellerId == seller.Id && !l.IsDeleted)
                .ToList();

            var payouts = _db.SellerPayouts
                .Where(p => p.SellerId == seller.Id && !p.IsDeleted && p.Status != PayoutStatus.Rejected)
                .ToList();

            decimal totalCredits = ledgerCredits.Sum(l => l.CreditPkr - l.DebitPkr);
            decimal totalPayouts = payouts.Sum(p => p.AmountPkr);

            var openReturns = _db.ReturnRequests
                .Include(r => r.Order)
                .Include(r => r.OrderItem)
                .Where(r => r.SellerId == seller.Id && !r.IsDeleted && r.Status == "Requested")
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            var vm = new SellerDashboardViewModel
            {
                Seller = seller,
                ActiveOffersCount = offers.Count(o => o.IsActive),
                PendingShipmentsCount = shipments.Count(s => s.Status == OrderStatus.Pending || s.Status == OrderStatus.Confirmed || s.Status == OrderStatus.Packed),
                LowStockItemsCount = offers.SelectMany(o => o.InventoryItems).Count(iv => !iv.IsDeleted && (iv.QuantityOnHand - iv.ReservedQuantity) <= iv.LowStockThreshold),
                GrossSalesPkr = orderItems.Sum(i => i.LineTotalPkr),
                TotalNetEarningsPkr = orderItems.Sum(i => i.SellerNetEarningsPkr),
                TotalPaidOutPkr = payouts.Where(p => p.Status == PayoutStatus.Paid).Sum(p => p.AmountPkr),
                AvailableBalancePkr = Math.Max(0m, totalCredits - totalPayouts),
                RecentShipments = shipments.Take(8).ToList(),
                OpenReturns = openReturns
            };

            return View(vm);
        }

        // GET: /Seller/Offers
        public ActionResult Offers()
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var offers = _db.SellerOffers
                .Include(o => o.Product)
                .Include(o => o.ProductVariant)
                .Include(o => o.InventoryItems.Select(iv => iv.Warehouse))
                .Where(o => o.SellerId == seller.Id && !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            ViewBag.Seller = seller;
            ViewBag.CatalogProducts = _db.Products
                .Where(p => !p.IsDeleted && p.Status == ProductStatus.Active)
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name + " (" + p.MasterSku + ")" })
                .ToList();

            return View(offers);
        }

        // POST: /Seller/CreateOffer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateOffer(CreateSellerOfferViewModel model)
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required offer fields correctly.";
                return RedirectToAction("Offers");
            }

            var warehouse = seller.Warehouses.FirstOrDefault(w => !w.IsDeleted && w.IsActive)
                            ?? _db.Warehouses.FirstOrDefault(w => w.SellerId == null && !w.IsDeleted);

            if (warehouse == null)
            {
                TempData["ErrorMessage"] = "No active warehouse found for your store.";
                return RedirectToAction("Offers");
            }

            decimal? validSalePrice = null;
            if (model.SalePricePkr.HasValue && model.SalePricePkr.Value > 0 && model.SalePricePkr.Value < model.RegularPricePkr)
            {
                validSalePrice = model.SalePricePkr;
            }

            var offer = new SellerOffer
            {
                ProductId = model.ProductId,
                SellerId = seller.Id,
                SellerSku = model.SellerSku.Trim().ToUpperInvariant(),
                Condition = OfferCondition.New,
                RegularPricePkr = model.RegularPricePkr,
                SalePricePkr = validSalePrice,
                IsExpressFulfilled = model.IsExpressFulfilled,
                FreeShipping = model.FreeShipping,
                WarrantyInfo = model.WarrantyInfo != null ? model.WarrantyInfo.Trim() : null,
                IsActive = true,
                IsBuyBoxWinner = !_db.SellerOffers.Any(o => o.ProductId == model.ProductId && !o.IsDeleted && o.IsActive)
            };

            _db.SellerOffers.Add(offer);
            _db.SaveChanges();

            var inv = new InventoryItem
            {
                SellerOfferId = offer.Id,
                WarehouseId = warehouse.Id,
                QuantityOnHand = model.InitialStockQuantity,
                ReservedQuantity = 0,
                LowStockThreshold = 5
            };
            _db.InventoryItems.Add(inv);
            _db.SaveChanges();

            _db.InventoryTransactions.Add(new InventoryTransaction
            {
                InventoryItemId = inv.Id,
                MovementType = StockMovementType.InitialStock,
                QuantityChange = model.InitialStockQuantity,
                BalanceAfter = model.InitialStockQuantity,
                ReferenceNumber = offer.SellerSku,
                Notes = "Initial stock on offer creation",
                PerformedByUserId = User.Identity.GetUserId()
            });
            _db.SaveChanges();

            TempData["SuccessMessage"] = "New offer listed and inventory initialized!";
            return RedirectToAction("Offers");
        }

        // POST: /Seller/UpdateOfferAndStock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOfferAndStock(int offerId, decimal regularPricePkr, decimal? salePricePkr, int newQuantityOnHand, bool isActive = false)
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var offer = _db.SellerOffers
                .Include(o => o.InventoryItems)
                .FirstOrDefault(o => o.Id == offerId && o.SellerId == seller.Id && !o.IsDeleted);

            if (offer != null)
            {
                offer.RegularPricePkr = Math.Max(1m, regularPricePkr);
                offer.SalePricePkr = (salePricePkr.HasValue && salePricePkr.Value > 0 && salePricePkr.Value < offer.RegularPricePkr)
                    ? salePricePkr
                    : null;
                offer.IsActive = isActive;

                var inv = offer.InventoryItems.FirstOrDefault(iv => !iv.IsDeleted);
                if (inv != null)
                {
                    int safeQty = Math.Max(inv.ReservedQuantity, newQuantityOnHand);
                    int diff = safeQty - inv.QuantityOnHand;
                    if (diff != 0)
                    {
                        inv.QuantityOnHand = safeQty;
                        _db.InventoryTransactions.Add(new InventoryTransaction
                        {
                            InventoryItemId = inv.Id,
                            MovementType = StockMovementType.ManualAdjustment,
                            QuantityChange = diff,
                            BalanceAfter = inv.QuantityOnHand - inv.ReservedQuantity,
                            ReferenceNumber = offer.SellerSku,
                            Notes = "Manual stock adjustment from Seller Center",
                            PerformedByUserId = User.Identity.GetUserId()
                        });
                    }
                }

                _db.SaveChanges();
                TempData["SuccessMessage"] = $"Updated offer {offer.SellerSku}.";
            }

            return RedirectToAction("Offers");
        }

        // GET: /Seller/Shipments
        public ActionResult Shipments()
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var shipments = _db.Shipments
                .Include(s => s.Order)
                .Include(s => s.Items.Select(i => i.SellerOffer.InventoryItems))
                .Where(s => s.SellerId == seller.Id && !s.IsDeleted)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            ViewBag.Seller = seller;
            return View(shipments);
        }

        // POST: /Seller/UpdateShipmentStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateShipmentStatus(int shipmentId, OrderStatus newStatus, string courierName, string trackingNumber)
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var shipment = _db.Shipments
                .Include(s => s.Order.Shipments)
                .Include(s => s.Items.Select(i => i.SellerOffer.InventoryItems))
                .FirstOrDefault(s => s.Id == shipmentId && s.SellerId == seller.Id && !s.IsDeleted);

            if (shipment == null)
            {
                return HttpNotFound();
            }

            var prevStatus = shipment.Status;
            shipment.Status = newStatus;
            if (!string.IsNullOrWhiteSpace(courierName)) shipment.CourierName = courierName.Trim();
            if (!string.IsNullOrWhiteSpace(trackingNumber)) shipment.TrackingNumber = trackingNumber.Trim();

            if (newStatus == OrderStatus.Shipped && !shipment.ShippedAt.HasValue)
            {
                shipment.ShippedAt = DateTime.UtcNow;

                if (prevStatus != OrderStatus.Shipped && prevStatus != OrderStatus.Delivered)
                {
                    foreach (var item in shipment.Items)
                    {
                        var inv = item.SellerOffer != null
                            ? item.SellerOffer.InventoryItems.FirstOrDefault(iv => !iv.IsDeleted && iv.ReservedQuantity >= item.Quantity)
                            : null;
                        if (inv != null)
                        {
                            inv.ReservedQuantity -= item.Quantity;
                            inv.QuantityOnHand = Math.Max(0, inv.QuantityOnHand - item.Quantity);

                            _db.InventoryTransactions.Add(new InventoryTransaction
                            {
                                InventoryItemId = inv.Id,
                                MovementType = StockMovementType.CustomerSale,
                                QuantityChange = -item.Quantity,
                                BalanceAfter = inv.QuantityOnHand - inv.ReservedQuantity,
                                ReferenceNumber = shipment.Order.OrderNumber,
                                Notes = $"Dispatched Shipment {shipment.ShipmentNumber}",
                                PerformedByUserId = User.Identity.GetUserId()
                            });
                        }
                    }
                }
            }

            if (newStatus == OrderStatus.Delivered)
            {
                if (!shipment.ShippedAt.HasValue) shipment.ShippedAt = DateTime.UtcNow;
                shipment.DeliveredAt = DateTime.UtcNow;

                if (shipment.Order.PaymentMethod == PaymentMethodType.CashOnDelivery)
                {
                    shipment.Order.PaymentStatus = PaymentStatus.Paid;
                }
            }

            foreach (var item in shipment.Items)
            {
                item.ItemStatus = newStatus;
            }

            var allShipments = shipment.Order.Shipments.Where(s => !s.IsDeleted).ToList();
            if (allShipments.All(s => s.Status == OrderStatus.Delivered))
                shipment.Order.OrderStatus = OrderStatus.Delivered;
            else if (allShipments.Any(s => s.Status == OrderStatus.Shipped || s.Status == OrderStatus.Delivered))
                shipment.Order.OrderStatus = OrderStatus.Shipped;
            else if (allShipments.Any(s => s.Status == OrderStatus.Packed))
                shipment.Order.OrderStatus = OrderStatus.Packed;
            else if (allShipments.Any(s => s.Status == OrderStatus.Confirmed))
                shipment.Order.OrderStatus = OrderStatus.Confirmed;

            _db.SaveChanges();
            TempData["SuccessMessage"] = $"Shipment {shipment.ShipmentNumber} updated to {newStatus}.";
            return RedirectToAction("Shipments");
        }

        // GET: /Seller/Finance
        public ActionResult Finance()
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var ledger = _db.FinancialLedgerEntries
                .Where(l => l.SellerId == seller.Id && !l.IsDeleted)
                .OrderByDescending(l => l.CreatedAt)
                .ToList();

            var payouts = _db.SellerPayouts
                .Where(p => p.SellerId == seller.Id && !p.IsDeleted)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            var returns = _db.ReturnRequests
                .Include(r => r.Order)
                .Include(r => r.OrderItem)
                .Where(r => r.SellerId == seller.Id && !r.IsDeleted)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            decimal netCredits = ledger.Sum(l => l.CreditPkr - l.DebitPkr);
            decimal committedPayouts = payouts.Where(p => p.Status != PayoutStatus.Rejected).Sum(p => p.AmountPkr);

            var vm = new SellerFinanceViewModel
            {
                Seller = seller,
                AvailableBalancePkr = Math.Max(0m, netCredits - committedPayouts),
                LedgerEntries = ledger,
                Payouts = payouts,
                ReturnRequests = returns
            };

            return View(vm);
        }

        // POST: /Seller/RequestPayout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestPayout(decimal amountPkr)
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            if (string.IsNullOrWhiteSpace(seller.BankName) || string.IsNullOrWhiteSpace(seller.AccountNumber))
            {
                TempData["ErrorMessage"] = "Please configure your Bank Name and Account Number in Store Settings before requesting a payout.";
                return RedirectToAction("Settings");
            }

            var ledger = _db.FinancialLedgerEntries.Where(l => l.SellerId == seller.Id && !l.IsDeleted).ToList();
            var payouts = _db.SellerPayouts.Where(p => p.SellerId == seller.Id && !p.IsDeleted && p.Status != PayoutStatus.Rejected).ToList();
            decimal available = Math.Max(0m, ledger.Sum(l => l.CreditPkr - l.DebitPkr) - payouts.Sum(p => p.AmountPkr));

            if (amountPkr <= 0 || amountPkr > available)
            {
                TempData["ErrorMessage"] = $"Invalid payout amount. Available balance is PKR {available:N0}.";
                return RedirectToAction("Finance");
            }

            _db.SellerPayouts.Add(new SellerPayout
            {
                PayoutReference = $"PO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                SellerId = seller.Id,
                AmountPkr = amountPkr,
                Status = PayoutStatus.Pending,
                BankNameSnapshot = seller.BankName,
                AccountNumberSnapshot = seller.AccountNumber
            });
            _db.SaveChanges();

            TempData["SuccessMessage"] = $"Payout request for PKR {amountPkr:N0} submitted to Admin.";
            return RedirectToAction("Finance");
        }

        // POST: /Seller/ResolveReturn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResolveReturn(int returnId, string decision, string notes)
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            var ret = _db.ReturnRequests
                .Include(r => r.Order)
                .FirstOrDefault(r => r.Id == returnId && r.SellerId == seller.Id && !r.IsDeleted);

            if (ret != null && ret.Status == "Requested")
            {
                ret.Status = decision == "Approve" ? "Approved" : "Rejected";
                ret.AdminOrSellerNotes = notes != null ? notes.Trim() : null;
                ret.ResolvedAt = DateTime.UtcNow;

                if (ret.Status == "Approved")
                {
                    _db.FinancialLedgerEntries.Add(new FinancialLedgerEntry
                    {
                        EntryType = "RefundDebit",
                        SellerId = seller.Id,
                        OrderId = ret.OrderId,
                        CreditPkr = 0m,
                        DebitPkr = ret.RefundAmountPkr,
                        RunningBalancePkr = -ret.RefundAmountPkr,
                        Description = $"Return approved ({ret.ReturnNumber}) for Order {ret.Order.OrderNumber}"
                    });
                }

                _db.SaveChanges();
                TempData["SuccessMessage"] = $"Return {ret.ReturnNumber} marked as {ret.Status}.";
            }

            return RedirectToAction("Finance");
        }

        // GET: /Seller/Settings
        public ActionResult Settings()
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }
            return View(seller);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Settings(Seller model)
        {
            var seller = GetCurrentSeller();
            if (seller == null)
            {
                return RedirectToAction("Register");
            }

            seller.StoreName = model.StoreName != null ? model.StoreName.Trim() : seller.StoreName;
            seller.ContactPhone = model.ContactPhone != null ? model.ContactPhone.Trim() : seller.ContactPhone;
            seller.BusinessAddress = model.BusinessAddress != null ? model.BusinessAddress.Trim() : seller.BusinessAddress;
            seller.City = model.City != null ? model.City.Trim() : seller.City;
            seller.StoreDescription = model.StoreDescription != null ? model.StoreDescription.Trim() : null;
            seller.TaxRegistrationNumber = model.TaxRegistrationNumber != null ? model.TaxRegistrationNumber.Trim() : null;
            seller.BankName = model.BankName != null ? model.BankName.Trim() : null;
            seller.AccountTitle = model.AccountTitle != null ? model.AccountTitle.Trim() : null;
            seller.AccountNumber = model.AccountNumber != null ? model.AccountNumber.Trim() : null;
            seller.Iban = model.Iban != null ? model.Iban.Trim() : null;

            _db.SaveChanges();
            TempData["SuccessMessage"] = "Store & payout settings saved.";
            return RedirectToAction("Settings");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}