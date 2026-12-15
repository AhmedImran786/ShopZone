using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Models.ViewModels;

namespace ShopZone.Web.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Admin
        public ActionResult Index()
        {
            var validOrders = _db.Orders
                .Where(o => !o.IsDeleted && o.OrderStatus != OrderStatus.Cancelled)
                .ToList();

            var validItems = _db.OrderItems
                .Where(oi => !oi.IsDeleted && oi.ItemStatus != OrderStatus.Cancelled)
                .ToList();

            var sellers = _db.Sellers.Where(s => !s.IsDeleted).ToList();

            var vm = new AdminDashboardViewModel
            {
                TotalGmvPkr = validOrders.Sum(o => o.GrandTotalPkr),
                TotalCommissionEarnedPkr = validItems.Sum(i => i.PlatformCommissionPkr),
                TotalOrdersCount = _db.Orders.Count(o => !o.IsDeleted),
                ActiveSellersCount = sellers.Count(s => s.ApprovalStatus == SellerApprovalStatus.Approved),
                PendingSellersCount = sellers.Count(s => s.ApprovalStatus == SellerApprovalStatus.Pending || s.ApprovalStatus == SellerApprovalStatus.UnderReview),
                PendingPayoutsCount = _db.SellerPayouts.Count(p => !p.IsDeleted && (p.Status == PayoutStatus.Pending || p.Status == PayoutStatus.Approved)),
                TotalProductsCount = _db.Products.Count(p => !p.IsDeleted),
                TotalCustomersCount = _db.Users.Count(),
                RecentOrders = _db.Orders
                    .Include(o => o.Items)
                    .Include(o => o.Shipments)
                    .Where(o => !o.IsDeleted)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(10)
                    .ToList(),
                PendingSellers = sellers
                    .Where(s => s.ApprovalStatus == SellerApprovalStatus.Pending || s.ApprovalStatus == SellerApprovalStatus.UnderReview)
                    .OrderByDescending(s => s.CreatedAt)
                    .ToList()
            };

            return View(vm);
        }

        // GET: /Admin/Sellers
        public ActionResult Sellers()
        {
            var sellers = _db.Sellers
                .Include(s => s.Offers)
                .Where(s => !s.IsDeleted)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            return View(sellers);
        }

        // POST: /Admin/UpdateSellerStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSellerStatus(int sellerId, SellerApprovalStatus status, decimal? customCommissionRate, bool isFeatured = false, string rejectionReason = null)
        {
            var seller = _db.Sellers.FirstOrDefault(s => s.Id == sellerId && !s.IsDeleted);
            if (seller != null)
            {
                seller.ApprovalStatus = status;
                seller.CustomCommissionRate = customCommissionRate;
                seller.IsFeatured = isFeatured;
                seller.RejectionReason = status == SellerApprovalStatus.Rejected ? rejectionReason?.Trim() : null;

                if (status == SellerApprovalStatus.Approved && !seller.ApprovedAt.HasValue)
                {
                    seller.ApprovedAt = DateTime.UtcNow;
                }

                _db.SaveChanges();
                TempData["SuccessMessage"] = $"Seller '{seller.StoreName}' updated to {status}.";
            }
            return RedirectToAction("Sellers");
        }

        // GET: /Admin/Orders
        public ActionResult Orders(string q)
        {
            var query = _db.Orders
                .Include(o => o.Items)
                .Include(o => o.Shipments.Select(s => s.Seller))
                .Where(o => !o.IsDeleted);

            if (!string.IsNullOrWhiteSpace(q))
            {
                string term = q.Trim();
                query = query.Where(o =>
                    o.OrderNumber.Contains(term) ||
                    o.CustomerEmail.Contains(term) ||
                    o.ShippingRecipientName.Contains(term) ||
                    o.ShippingCity.Contains(term));
            }

            ViewBag.SearchQuery = q;
            return View(query.OrderByDescending(o => o.CreatedAt).Take(100).ToList());
        }

        // POST: /Admin/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOrderStatus(int orderId, OrderStatus orderStatus, PaymentStatus paymentStatus)
        {
            var order = _db.Orders
                .Include(o => o.Shipments)
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId && !o.IsDeleted);

            if (order != null)
            {
                order.OrderStatus = orderStatus;
                order.PaymentStatus = paymentStatus;
                foreach (var s in order.Shipments) s.Status = orderStatus;
                foreach (var i in order.Items) i.ItemStatus = orderStatus;

                _db.SaveChanges();
                TempData["SuccessMessage"] = $"Order #{order.OrderNumber} updated ({orderStatus} / {paymentStatus}).";
            }
            return RedirectToAction("Orders");
        }

        // GET: /Admin/Finance
        public ActionResult Finance()
        {
            var vm = new AdminFinanceViewModel
            {
                Payouts = _db.SellerPayouts
                    .Include(p => p.Seller)
                    .Where(p => !p.IsDeleted)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToList(),
                CommissionRules = _db.CommissionRules
                    .Include(r => r.Category)
                    .Include(r => r.Seller)
                    .Where(r => !r.IsDeleted)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList(),
                RecentLedgerEntries = _db.FinancialLedgerEntries
                    .Include(l => l.Seller)
                    .Where(l => !l.IsDeleted)
                    .OrderByDescending(l => l.CreatedAt)
                    .Take(30)
                    .ToList(),
                Categories = _db.Categories.Where(c => !c.IsDeleted && c.IsActive).OrderBy(c => c.Name).ToList(),
                Sellers = _db.Sellers.Where(s => !s.IsDeleted && !s.IsPlatformOwned).OrderBy(s => s.StoreName).ToList()
            };

            return View(vm);
        }

        // POST: /Admin/ProcessPayout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcessPayout(int payoutId, PayoutStatus newStatus, string bankTransferReference, string adminNotes)
        {
            var payout = _db.SellerPayouts
                .Include(p => p.Seller)
                .FirstOrDefault(p => p.Id == payoutId && !p.IsDeleted);

            if (payout != null)
            {
                var prevStatus = payout.Status;
                payout.Status = newStatus;
                payout.BankTransferReference = bankTransferReference?.Trim();
                payout.AdminNotes = adminNotes?.Trim();

                if (newStatus == PayoutStatus.Paid && prevStatus != PayoutStatus.Paid)
                {
                    payout.ProcessedAt = DateTime.UtcNow;

                    _db.FinancialLedgerEntries.Add(new FinancialLedgerEntry
                    {
                        EntryType = "SellerPayout",
                        SellerId = payout.SellerId,
                        SellerPayoutId = payout.Id,
                        CreditPkr = 0m,
                        DebitPkr = payout.AmountPkr,
                        RunningBalancePkr = -payout.AmountPkr,
                        Description = $"Payout {payout.PayoutReference} transferred (Ref: {payout.BankTransferReference ?? "Bank Transfer"})"
                    });
                }

                _db.SaveChanges();
                TempData["SuccessMessage"] = $"Payout {payout.PayoutReference} marked as {newStatus}.";
            }

            return RedirectToAction("Finance");
        }

        // POST: /Admin/CreateCommissionRule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCommissionRule(string name, int? categoryId, int? sellerId, decimal commissionRatePercent)
        {
            if (string.IsNullOrWhiteSpace(name) || commissionRatePercent < 0 || commissionRatePercent > 100)
            {
                TempData["ErrorMessage"] = "Please provide a valid rule name and commission percentage (0-100).";
                return RedirectToAction("Finance");
            }

            _db.CommissionRules.Add(new CommissionRule
            {
                Name = name.Trim(),
                CategoryId = categoryId,
                SellerId = sellerId,
                CommissionRatePercent = commissionRatePercent,
                IsActive = true
            });
            _db.SaveChanges();

            TempData["SuccessMessage"] = $"Commission rule '{name}' created.";
            return RedirectToAction("Finance");
        }

        // GET: /Admin/Coupons
        public ActionResult Coupons()
        {
            var coupons = _db.Coupons
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(coupons);
        }

        // POST: /Admin/CreateCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCoupon(CreateCouponViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required coupon fields.";
                return RedirectToAction("Coupons");
            }

            string cleanCode = model.Code.Trim().ToUpperInvariant();
            if (_db.Coupons.Any(c => c.Code == cleanCode && !c.IsDeleted))
            {
                TempData["ErrorMessage"] = $"Coupon code '{cleanCode}' already exists.";
                return RedirectToAction("Coupons");
            }

            _db.Coupons.Add(new Coupon
            {
                Code = cleanCode,
                Title = model.Title.Trim(),
                DiscountType = model.DiscountType,
                DiscountValue = model.DiscountValue,
                MinimumOrderAmountPkr = model.MinimumOrderAmountPkr,
                MaxDiscountAmountPkr = model.MaxDiscountAmountPkr,
                StartDate = model.StartDate,
                EndDate = model.EndDate.AddDays(1).AddSeconds(-1),
                TotalUsageLimit = model.TotalUsageLimit,
                PerCustomerLimit = 1,
                IsActive = true
            });
            _db.SaveChanges();

            TempData["SuccessMessage"] = $"Promo coupon '{cleanCode}' created!";
            return RedirectToAction("Coupons");
        }

        // POST: /Admin/ToggleCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleCoupon(int couponId)
        {
            var coupon = _db.Coupons.FirstOrDefault(c => c.Id == couponId && !c.IsDeleted);
            if (coupon != null)
            {
                coupon.IsActive = !coupon.IsActive;
                _db.SaveChanges();
                TempData["SuccessMessage"] = $"Coupon '{coupon.Code}' is now {(coupon.IsActive ? "Active" : "Disabled")}.";
            }
            return RedirectToAction("Coupons");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}