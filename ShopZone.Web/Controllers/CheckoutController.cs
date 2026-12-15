using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Models.ViewModels;

namespace ShopZone.Web.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Checkout
        public ActionResult Index()
        {
            var cart = GetActiveCart();
            if (cart == null || !cart.Items.Any(i => !i.IsDeleted))
            {
                TempData["ErrorMessage"] = "Your shopping cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var cartVm = BuildCartSummary(cart);
            if (!cartVm.Items.Any())
            {
                TempData["ErrorMessage"] = "No valid items remain in your cart.";
                return RedirectToAction("Index", "Cart");
            }

            var vm = new CheckoutViewModel
            {
                Cart = cartVm,
                PaymentMethod = PaymentMethodType.CashOnDelivery
            };

            if (User.Identity.IsAuthenticated)
            {
                string userId = User.Identity.GetUserId();
                var user = _db.Users.FirstOrDefault(u => u.Id == userId);
                var addresses = _db.CustomerAddresses
                    .Where(a => a.UserId == userId && !a.IsDeleted)
                    .OrderByDescending(a => a.IsDefaultShipping)
                    .ThenByDescending(a => a.CreatedAt)
                    .ToList();

                vm.SavedAddresses = addresses;
                vm.CustomerEmail = user?.Email;
                vm.ShippingRecipientName = user?.FullName;
                vm.ShippingPhone = user?.PhoneNumber;

                var defaultAddr = addresses.FirstOrDefault();
                if (defaultAddr != null)
                {
                    vm.SelectedAddressId = defaultAddr.Id;
                    vm.ShippingRecipientName = defaultAddr.RecipientName;
                    vm.ShippingPhone = defaultAddr.PhoneNumber;
                    vm.ShippingAddressLine = defaultAddr.StreetAddress;
                    vm.ShippingArea = defaultAddr.AreaOrSector;
                    vm.ShippingCity = defaultAddr.City;
                    vm.ShippingProvince = defaultAddr.Province;
                    vm.ShippingPostalCode = defaultAddr.PostalCode;
                }
            }

            return View(vm);
        }

        // POST: /Checkout/PlaceOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(CheckoutViewModel model)
        {
            var cart = GetActiveCart();
            if (cart == null || !cart.Items.Any(i => !i.IsDeleted))
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            string userId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;

            // Populate from saved address if selected
            if (!string.IsNullOrEmpty(userId) && model.SelectedAddressId.HasValue && model.SelectedAddressId.Value > 0)
            {
                var saved = _db.CustomerAddresses.FirstOrDefault(a =>
                    a.Id == model.SelectedAddressId.Value && a.UserId == userId && !a.IsDeleted);

                if (saved != null)
                {
                    model.ShippingRecipientName = saved.RecipientName;
                    model.ShippingPhone = saved.PhoneNumber;
                    model.ShippingAddressLine = saved.StreetAddress;
                    model.ShippingArea = saved.AreaOrSector;
                    model.ShippingCity = saved.City;
                    model.ShippingProvince = saved.Province;
                    model.ShippingPostalCode = saved.PostalCode;
                    ModelState.Clear();
                }
            }

            var cartVm = BuildCartSummary(cart);
            model.Cart = cartVm;

            if (!ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    model.SavedAddresses = _db.CustomerAddresses
                        .Where(a => a.UserId == userId && !a.IsDeleted)
                        .OrderByDescending(a => a.IsDefaultShipping)
                        .ToList();
                }
                return View("Index", model);
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    var now = DateTime.UtcNow;
                    string orderNumber = $"SZ-{now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

                    bool isDigitalPaid = model.PaymentMethod == PaymentMethodType.CreditDebitCard ||
                                         model.PaymentMethod == PaymentMethodType.JazzCash ||
                                         model.PaymentMethod == PaymentMethodType.EasyPaisa;

                    var order = new Order
                    {
                        OrderNumber = orderNumber,
                        CustomerUserId = userId,
                        CustomerEmail = model.CustomerEmail.Trim(),
                        ShippingRecipientName = model.ShippingRecipientName.Trim(),
                        ShippingPhone = model.ShippingPhone.Trim(),
                        ShippingAddressLine = model.ShippingAddressLine.Trim(),
                        ShippingArea = model.ShippingArea?.Trim(),
                        ShippingCity = model.ShippingCity.Trim(),
                        ShippingProvince = model.ShippingProvince.Trim(),
                        ShippingPostalCode = model.ShippingPostalCode?.Trim(),
                        SubtotalPkr = cartVm.SubtotalPkr,
                        ShippingTotalPkr = cartVm.ShippingFeePkr,
                        DiscountTotalPkr = cartVm.CouponDiscountPkr,
                        TaxTotalPkr = 0m,
                        GrandTotalPkr = cartVm.GrandTotalPkr,
                        CouponCode = cartVm.AppliedCouponCode,
                        PaymentMethod = model.PaymentMethod,
                        PaymentStatus = isDigitalPaid ? PaymentStatus.Paid : PaymentStatus.Pending,
                        OrderStatus = isDigitalPaid ? OrderStatus.Confirmed : OrderStatus.Pending,
                        CustomerNotes = model.CustomerNotes?.Trim()
                    };

                    _db.Orders.Add(order);
                    _db.SaveChanges();

                    // Group cart items by SellerId -> 1 Shipment per Seller
                    var offerIds = cartVm.Items.Select(i => i.SellerOfferId).ToList();
                    var offersMap = _db.SellerOffers
                        .Include(o => o.Product)
                        .Include(o => o.ProductVariant)
                        .Include(o => o.Seller)
                        .Include(o => o.InventoryItems)
                        .Where(o => offerIds.Contains(o.Id))
                        .ToDictionary(o => o.Id);

                    var commissionRules = _db.CommissionRules.Where(r => !r.IsDeleted && r.IsActive).ToList();

                    var itemsBySeller = cartVm.Items.GroupBy(i => i.SellerId).ToList();
                    int shipmentSeq = 1;

                    foreach (var sellerGroup in itemsBySeller)
                    {
                        int sellerId = sellerGroup.Key;
                        var firstOffer = offersMap[sellerGroup.First().SellerOfferId];
                        bool isExpress = firstOffer.IsExpressFulfilled;

                        var shipment = new Shipment
                        {
                            ShipmentNumber = $"{orderNumber}-S{shipmentSeq++}",
                            OrderId = order.Id,
                            SellerId = sellerId,
                            CourierName = isExpress ? "ShopZone Express Logistics" : "TCS / Leopards Courier",
                            TrackingNumber = $"TRK{now:yyMMdd}{new Random().Next(100000, 999999)}",
                            Status = order.OrderStatus
                        };
                        _db.Shipments.Add(shipment);
                        _db.SaveChanges();

                        decimal sellerNetTotal = 0m;

                        foreach (var ci in sellerGroup)
                        {
                            var offer = offersMap[ci.SellerOfferId];

                            // Validate & reserve warehouse inventory
                            var invItem = offer.InventoryItems
                                .Where(iv => !iv.IsDeleted && (iv.QuantityOnHand - iv.ReservedQuantity) >= ci.Quantity)
                                .OrderByDescending(iv => iv.QuantityOnHand - iv.ReservedQuantity)
                                .FirstOrDefault();

                            if (invItem == null)
                            {
                                throw new InvalidOperationException($"Insufficient stock for {offer.Product.Name}.");
                            }

                            invItem.ReservedQuantity += ci.Quantity;

                            _db.InventoryTransactions.Add(new InventoryTransaction
                            {
                                InventoryItemId = invItem.Id,
                                MovementType = StockMovementType.StockReservation,
                                QuantityChange = -ci.Quantity,
                                BalanceAfter = invItem.QuantityOnHand - invItem.ReservedQuantity,
                                ReferenceNumber = orderNumber,
                                Notes = $"Reserved for Order {orderNumber}",
                                PerformedByUserId = userId
                            });

                            // Proportional coupon discount allocation
                            decimal lineGross = offer.EffectivePricePkr * ci.Quantity;
                            decimal lineDiscount = (cartVm.SubtotalPkr > 0 && cartVm.CouponDiscountPkr > 0)
                                ? Math.Round((lineGross / cartVm.SubtotalPkr) * cartVm.CouponDiscountPkr, 2)
                                : 0m;
                            decimal lineNet = Math.Max(0m, lineGross - lineDiscount);

                            // Resolve commission rate (Seller override -> Seller rule -> Category rule -> Global rule -> 10% default)
                            var rule = commissionRules.FirstOrDefault(r => r.SellerId == sellerId)
                                       ?? commissionRules.FirstOrDefault(r => r.CategoryId == offer.Product.CategoryId && r.SellerId == null)
                                       ?? commissionRules.FirstOrDefault(r => r.SellerId == null && r.CategoryId == null);

                            decimal commRate = offer.Seller.CustomCommissionRate
                                               ?? rule?.CommissionRatePercent
                                               ?? (offer.Seller.IsPlatformOwned ? 0m : 10m);

                            decimal platformComm = Math.Round((lineNet * commRate) / 100m, 2);
                            decimal sellerNet = Math.Max(0m, lineNet - platformComm);
                            sellerNetTotal += sellerNet;

                            _db.OrderItems.Add(new OrderItem
                            {
                                OrderId = order.Id,
                                SellerId = sellerId,
                                SellerOfferId = offer.Id,
                                ShipmentId = shipment.Id,
                                ProductNameSnapshot = offer.Product.Name,
                                VariantTitleSnapshot = offer.ProductVariant?.VariantTitle,
                                SkuSnapshot = offer.SellerSku ?? offer.Product.MasterSku,
                                Quantity = ci.Quantity,
                                UnitPricePkr = offer.EffectivePricePkr,
                                DiscountAmountPkr = lineDiscount,
                                LineTotalPkr = lineNet,
                                CommissionRatePercent = commRate,
                                PlatformCommissionPkr = platformComm,
                                SellerNetEarningsPkr = sellerNet,
                                ItemStatus = order.OrderStatus
                            });
                        }

                        // Record Seller Ledger Credit
                        _db.FinancialLedgerEntries.Add(new FinancialLedgerEntry
                        {
                            EntryType = "OrderCredit",
                            SellerId = sellerId,
                            OrderId = order.Id,
                            CreditPkr = sellerNetTotal,
                            DebitPkr = 0m,
                            RunningBalancePkr = sellerNetTotal,
                            Description = $"Net earnings for Order {orderNumber} (Shipment {shipment.ShipmentNumber})"
                        });
                    }

                    // Record Payment Transaction
                    _db.PaymentTransactions.Add(new PaymentTransaction
                    {
                        OrderId = order.Id,
                        TransactionReference = $"PAY-{now:yyyyMMddHHmmss}-{new Random().Next(100, 999)}",
                        PaymentMethod = model.PaymentMethod,
                        GatewayName = model.PaymentMethod.ToString(),
                        AmountPkr = order.GrandTotalPkr,
                        Status = order.PaymentStatus,
                        PaidAt = isDigitalPaid ? (DateTime?)now : null
                    });

                    // Increment coupon usage if applied
                    if (!string.IsNullOrWhiteSpace(cartVm.AppliedCouponCode))
                    {
                        var coupon = _db.Coupons.FirstOrDefault(c => c.Code == cartVm.AppliedCouponCode && !c.IsDeleted);
                        if (coupon != null) coupon.TimesUsed += 1;
                    }

                    // Optionally save address for logged-in user
                    if (!string.IsNullOrEmpty(userId) && model.SaveAddressToProfile &&
                        (!model.SelectedAddressId.HasValue || model.SelectedAddressId.Value == 0))
                    {
                        bool hasAny = _db.CustomerAddresses.Any(a => a.UserId == userId && !a.IsDeleted);
                        _db.CustomerAddresses.Add(new CustomerAddress
                        {
                            UserId = userId,
                            Label = "Home",
                            RecipientName = order.ShippingRecipientName,
                            PhoneNumber = order.ShippingPhone,
                            StreetAddress = order.ShippingAddressLine,
                            AreaOrSector = order.ShippingArea,
                            City = order.ShippingCity,
                            Province = order.ShippingProvince,
                            PostalCode = order.ShippingPostalCode,
                            IsDefaultShipping = !hasAny,
                            IsDefaultBilling = !hasAny
                        });
                    }

                    // Clear active cart items
                    foreach (var item in cart.Items.Where(i => !i.IsDeleted))
                    {
                        item.IsDeleted = true;
                    }
                    cart.AppliedCouponCode = null;

                    _db.SaveChanges();
                    tx.Commit();

                    TempData["SuccessMessage"] = $"Order #{orderNumber} placed successfully!";
                    return RedirectToAction("Details", "Order", new { orderNumber, email = order.CustomerEmail });
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    TempData["ErrorMessage"] = "Could not complete checkout: " + ex.Message;
                    return RedirectToAction("Index", "Cart");
                }
            }
        }

        private ShoppingCart GetActiveCart()
        {
            string userId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            string guestToken = Request.Cookies["SZ_GuestToken"]?.Value;

            if (!string.IsNullOrEmpty(userId))
                return _db.ShoppingCarts.Include(c => c.Items).FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);

            if (!string.IsNullOrEmpty(guestToken))
                return _db.ShoppingCarts.Include(c => c.Items).FirstOrDefault(c => c.GuestToken == guestToken && c.UserId == null && !c.IsDeleted);

            return null;
        }

        private CartPageViewModel BuildCartSummary(ShoppingCart cart)
        {
            using (var cartCtrl = new CartController())
            {
                return cartCtrl.BuildCartViewModel(cart);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}