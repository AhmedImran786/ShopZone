using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Models.ViewModels;

namespace ShopZone.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Order/Track
        public ActionResult Track()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Track(string orderNumber, string email)
        {
            if (string.IsNullOrWhiteSpace(orderNumber) || string.IsNullOrWhiteSpace(email))
            {
                TempData["ErrorMessage"] = "Please enter both your Order Number and Email Address.";
                return View();
            }

            string cleanOrder = orderNumber.Trim().ToUpperInvariant();
            string cleanEmail = email.Trim().ToLowerInvariant();

            var order = _db.Orders.FirstOrDefault(o =>
                !o.IsDeleted &&
                o.OrderNumber.ToUpper() == cleanOrder &&
                o.CustomerEmail.ToLower() == cleanEmail);

            if (order == null)
            {
                TempData["ErrorMessage"] = "No matching order found. Please check your Order Number and Email.";
                return View();
            }

            return RedirectToAction("Details", new { orderNumber = order.OrderNumber, email = order.CustomerEmail });
        }

        // GET: /Order/Details?orderNumber=SZ-...&email=...
        public ActionResult Details(string orderNumber, string email)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return RedirectToAction("Track");

            var order = _db.Orders
                .Include(o => o.Items.Select(i => i.Seller))
                .Include(o => o.Shipments.Select(s => s.Seller))
                .Include(o => o.Shipments.Select(s => s.Items))
                .Include(o => o.Payments)
                .FirstOrDefault(o => !o.IsDeleted && o.OrderNumber == orderNumber);

            if (order == null)
                return HttpNotFound("Order not found.");

            string currentUserId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            bool isOwner = !string.IsNullOrEmpty(currentUserId) && order.CustomerUserId == currentUserId;
            bool emailMatches = !string.IsNullOrWhiteSpace(email) &&
                                string.Equals(order.CustomerEmail, email.Trim(), StringComparison.OrdinalIgnoreCase);

            if (!isOwner && !emailMatches && !User.IsInRole("Admin") && !User.IsInRole("SuperAdmin"))
            {
                return RedirectToAction("Track");
            }

            var returns = _db.ReturnRequests
                .Where(r => r.OrderId == order.Id && !r.IsDeleted)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            var vm = new OrderDetailsViewModel
            {
                Order = order,
                ReturnRequests = returns,
                CanCancel = order.OrderStatus == OrderStatus.Pending || order.OrderStatus == OrderStatus.Confirmed,
                CanRequestReturn = order.OrderStatus == OrderStatus.Delivered
            };

            return View(vm);
        }

        // POST: /Order/CancelOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelOrder(string orderNumber, string email, string reason)
        {
            var order = _db.Orders
                .Include(o => o.Items.Select(i => i.SellerOffer.InventoryItems))
                .Include(o => o.Shipments)
                .FirstOrDefault(o => !o.IsDeleted && o.OrderNumber == orderNumber);

            if (order == null) return HttpNotFound();

            if (order.OrderStatus != OrderStatus.Pending && order.OrderStatus != OrderStatus.Confirmed)
            {
                TempData["ErrorMessage"] = "This order has already been packed or shipped and cannot be cancelled.";
                return RedirectToAction("Details", new { orderNumber, email });
            }

            string currentUserId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            order.OrderStatus = OrderStatus.Cancelled;
            order.CancellationReason = string.IsNullOrWhiteSpace(reason) ? "Cancelled by customer" : reason.Trim();
            order.CancelledAt = DateTime.UtcNow;

            foreach (var ship in order.Shipments) ship.Status = OrderStatus.Cancelled;

            foreach (var item in order.Items)
            {
                item.ItemStatus = OrderStatus.Cancelled;
                var inv = item.SellerOffer?.InventoryItems.FirstOrDefault(iv => !iv.IsDeleted && iv.ReservedQuantity >= item.Quantity);
                if (inv != null)
                {
                    inv.ReservedQuantity -= item.Quantity;
                    _db.InventoryTransactions.Add(new InventoryTransaction
                    {
                        InventoryItemId = inv.Id,
                        MovementType = StockMovementType.ReservationRelease,
                        QuantityChange = item.Quantity,
                        BalanceAfter = inv.QuantityOnHand - inv.ReservedQuantity,
                        ReferenceNumber = order.OrderNumber,
                        Notes = $"Released stock from cancelled Order {order.OrderNumber}",
                        PerformedByUserId = currentUserId
                    });
                }
            }

            _db.SaveChanges();
            TempData["SuccessMessage"] = $"Order #{orderNumber} has been cancelled and reserved stock released.";
            return RedirectToAction("Details", new { orderNumber, email });
        }

        // POST: /Order/RequestReturn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestReturn(string orderNumber, string email, int orderItemId, int quantity, string reason, string comments)
        {
            var order = _db.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => !o.IsDeleted && o.OrderNumber == orderNumber);

            if (order == null) return HttpNotFound();

            var item = order.Items.FirstOrDefault(i => i.Id == orderItemId);
            if (item == null || order.OrderStatus != OrderStatus.Delivered)
            {
                TempData["ErrorMessage"] = "Return requests are only eligible for delivered items.";
                return RedirectToAction("Details", new { orderNumber, email });
            }

            int validQty = Math.Max(1, Math.Min(quantity, item.Quantity));
            decimal unitRefund = item.Quantity > 0 ? Math.Round(item.LineTotalPkr / item.Quantity, 2) : item.UnitPricePkr;

            _db.ReturnRequests.Add(new ReturnRequest
            {
                ReturnNumber = $"RET-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                OrderId = order.Id,
                OrderItemId = item.Id,
                SellerId = item.SellerId,
                Quantity = validQty,
                Reason = string.IsNullOrWhiteSpace(reason) ? "Item defective / Not as described" : reason.Trim(),
                Comments = comments?.Trim(),
                Status = "Requested",
                RefundAmountPkr = unitRefund * validQty
            });

            _db.SaveChanges();
            TempData["SuccessMessage"] = "Your return request has been submitted to the seller for review.";
            return RedirectToAction("Details", new { orderNumber, email });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}