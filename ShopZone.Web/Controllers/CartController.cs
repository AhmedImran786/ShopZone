using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using ShopZone.Web.Data;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Models.ViewModels;

namespace ShopZone.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Cart
        public ActionResult Index()
        {
            var cart = GetOrCreateActiveCart();
            var vm = BuildCartViewModel(cart);
            return View(vm);
        }

        // POST: /Cart/AddToCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddToCart(int sellerOfferId, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var offer = _db.SellerOffers
                .Include(o => o.Product)
                .Include(o => o.InventoryItems)
                .FirstOrDefault(o => o.Id == sellerOfferId && !o.IsDeleted && o.IsActive);

            if (offer == null)
            {
                TempData["ErrorMessage"] = "This seller offer is no longer available.";
                return RedirectToAction("Index", "Catalog");
            }

            int availableStock = offer.InventoryItems
                .Where(i => !i.IsDeleted)
                .Sum(i => i.QuantityOnHand - i.ReservedQuantity);

            if (availableStock <= 0)
            {
                TempData["ErrorMessage"] = "Sorry, this item is currently out of stock.";
                return RedirectToAction("Details", "Product", new { slug = offer.Product.Slug });
            }

            var cart = GetOrCreateActiveCart();
            var existingItem = cart.Items.FirstOrDefault(i => !i.IsDeleted && i.SellerOfferId == sellerOfferId);

            if (existingItem != null)
            {
                int desiredQty = existingItem.Quantity + quantity;
                existingItem.Quantity = Math.Min(desiredQty, Math.Min(availableStock, offer.MaxOrderQuantity));
                existingItem.UnitPriceSnapshotPkr = offer.EffectivePricePkr;
            }
            else
            {
                int cappedQty = Math.Min(quantity, Math.Min(availableStock, offer.MaxOrderQuantity));
                _db.CartItems.Add(new CartItem
                {
                    ShoppingCartId = cart.Id,
                    SellerOfferId = offer.Id,
                    Quantity = cappedQty,
                    UnitPriceSnapshotPkr = offer.EffectivePricePkr
                });
            }

            cart.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();

            TempData["SuccessMessage"] = $"Added \"{offer.Product.Name}\" to your shopping cart.";
            return RedirectToAction("Index");
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateQuantity(int cartItemId, int quantity)
        {
            var cart = GetOrCreateActiveCart();
            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId && !i.IsDeleted);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    item.IsDeleted = true;
                    TempData["SuccessMessage"] = "Item removed from cart.";
                }
                else
                {
                    var offer = _db.SellerOffers
                        .Include(o => o.InventoryItems)
                        .FirstOrDefault(o => o.Id == item.SellerOfferId);

                    int availableStock = offer != null
                        ? offer.InventoryItems.Where(iv => !iv.IsDeleted).Sum(iv => iv.QuantityOnHand - iv.ReservedQuantity)
                        : 1;

                    item.Quantity = Math.Min(quantity, Math.Max(1, availableStock));
                    if (offer != null)
                    {
                        item.UnitPriceSnapshotPkr = offer.EffectivePricePkr;
                    }
                    TempData["SuccessMessage"] = "Cart quantity updated.";
                }

                cart.UpdatedAt = DateTime.UtcNow;
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // POST: /Cart/RemoveItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveItem(int cartItemId)
        {
            var cart = GetOrCreateActiveCart();
            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId && !i.IsDeleted);
            if (item != null)
            {
                item.IsDeleted = true;
                cart.UpdatedAt = DateTime.UtcNow;
                _db.SaveChanges();
                TempData["SuccessMessage"] = "Item removed from your cart.";
            }

            return RedirectToAction("Index");
        }

        // POST: /Cart/ApplyCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyCoupon(string couponCode)
        {
            var cart = GetOrCreateActiveCart();
            if (string.IsNullOrWhiteSpace(couponCode))
            {
                cart.AppliedCouponCode = null;
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            string normalized = couponCode.Trim().ToUpperInvariant();
            var now = DateTime.UtcNow;
            var coupon = _db.Coupons.FirstOrDefault(c =>
                !c.IsDeleted && c.IsActive &&
                c.Code == normalized &&
                c.StartDate <= now && c.EndDate >= now);

            if (coupon == null)
            {
                TempData["ErrorMessage"] = $"Promo code \"{normalized}\" is invalid or expired.";
                return RedirectToAction("Index");
            }

            var vm = BuildCartViewModel(cart);
            if (vm.SubtotalPkr < coupon.MinimumOrderAmountPkr)
            {
                TempData["ErrorMessage"] = $"Code {normalized} requires a minimum subtotal of PKR {coupon.MinimumOrderAmountPkr:N0}.";
                return RedirectToAction("Index");
            }

            cart.AppliedCouponCode = normalized;
            _db.SaveChanges();
            TempData["SuccessMessage"] = $"Coupon {normalized} applied successfully!";
            return RedirectToAction("Index");
        }

        public ShoppingCart GetOrCreateActiveCart()
        {
            string userId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            string guestToken = Request.Cookies["SZ_GuestToken"]?.Value;

            ShoppingCart userCart = !string.IsNullOrEmpty(userId)
                ? _db.ShoppingCarts
                    .Include(c => c.Items)
                    .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted)
                : null;

            ShoppingCart guestCart = !string.IsNullOrEmpty(guestToken)
                ? _db.ShoppingCarts
                    .Include(c => c.Items)
                    .FirstOrDefault(c => c.GuestToken == guestToken && c.UserId == null && !c.IsDeleted)
                : null;

            // Merge guest cart into logged-in user cart seamlessly
            if (!string.IsNullOrEmpty(userId) && guestCart != null)
            {
                if (userCart == null)
                {
                    guestCart.UserId = userId;
                    guestCart.GuestToken = null;
                    _db.SaveChanges();
                    userCart = guestCart;
                }
                else
                {
                    foreach (var gItem in guestCart.Items.Where(i => !i.IsDeleted).ToList())
                    {
                        var match = userCart.Items.FirstOrDefault(i => !i.IsDeleted && i.SellerOfferId == gItem.SellerOfferId);
                        if (match != null)
                        {
                            match.Quantity += gItem.Quantity;
                        }
                        else
                        {
                            _db.CartItems.Add(new CartItem
                            {
                                ShoppingCartId = userCart.Id,
                                SellerOfferId = gItem.SellerOfferId,
                                Quantity = gItem.Quantity,
                                UnitPriceSnapshotPkr = gItem.UnitPriceSnapshotPkr
                            });
                        }
                        gItem.IsDeleted = true;
                    }
                    guestCart.IsDeleted = true;
                    _db.SaveChanges();
                }
            }

            if (userCart != null) return userCart;
            if (guestCart != null) return guestCart;

            if (string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(guestToken))
            {
                guestToken = Guid.NewGuid().ToString("N");
                Response.Cookies.Add(new HttpCookie("SZ_GuestToken", guestToken)
                {
                    Expires = DateTime.UtcNow.AddDays(30),
                    HttpOnly = true
                });
            }

            var newCart = new ShoppingCart
            {
                UserId = userId,
                GuestToken = string.IsNullOrEmpty(userId) ? guestToken : null,
                UpdatedAt = DateTime.UtcNow
            };
            _db.ShoppingCarts.Add(newCart);
            _db.SaveChanges();

            return _db.ShoppingCarts.Include(c => c.Items).First(c => c.Id == newCart.Id);
        }

        public CartPageViewModel BuildCartViewModel(ShoppingCart cart)
        {
            var activeCartItems = cart.Items.Where(i => !i.IsDeleted).ToList();
            var offerIds = activeCartItems.Select(i => i.SellerOfferId).ToList();

            var offers = _db.SellerOffers
                .Include(o => o.Product.Images)
                .Include(o => o.Seller)
                .Include(o => o.InventoryItems)
                .Where(o => offerIds.Contains(o.Id))
                .ToDictionary(o => o.Id);

            var itemVms = new List<CartItemViewModel>();
            foreach (var ci in activeCartItems)
            {
                if (!offers.TryGetValue(ci.SellerOfferId, out var offer) || offer.IsDeleted || !offer.IsActive)
                    continue;

                var primaryImg = offer.Product.Images.FirstOrDefault(i => i.IsPrimary && !i.IsDeleted)
                                 ?? offer.Product.Images.FirstOrDefault(i => !i.IsDeleted);

                int stock = offer.InventoryItems.Where(iv => !iv.IsDeleted).Sum(iv => iv.QuantityOnHand - iv.ReservedQuantity);

                itemVms.Add(new CartItemViewModel
                {
                    CartItemId = ci.Id,
                    SellerOfferId = offer.Id,
                    ProductId = offer.ProductId,
                    ProductName = offer.Product.Name,
                    ProductSlug = offer.Product.Slug,
                    ImageUrl = primaryImg?.ImageUrl ?? "https://placehold.co/200x200",
                    SellerId = offer.SellerId,
                    SellerName = offer.Seller?.StoreName ?? "ShopZone",
                    IsExpress = offer.IsExpressFulfilled,
                    UnitPricePkr = offer.EffectivePricePkr,
                    RegularPricePkr = offer.RegularPricePkr,
                    Quantity = ci.Quantity,
                    MaxAvailableStock = Math.Max(stock, 0)
                });
            }

            decimal subtotal = itemVms.Sum(x => x.LineTotalPkr);
            decimal freeThreshold = 3000m;
            decimal shipping = (subtotal == 0m || subtotal >= freeThreshold) ? 0m : 250m;
            decimal discount = 0m;

            if (!string.IsNullOrWhiteSpace(cart.AppliedCouponCode) && subtotal > 0)
            {
                var now = DateTime.UtcNow;
                var coupon = _db.Coupons.FirstOrDefault(c =>
                    !c.IsDeleted && c.IsActive &&
                    c.Code == cart.AppliedCouponCode &&
                    c.StartDate <= now && c.EndDate >= now);

                if (coupon != null && subtotal >= coupon.MinimumOrderAmountPkr)
                {
                    if (coupon.DiscountType == DiscountType.FixedAmount)
                    {
                        discount = coupon.DiscountValue;
                    }
                    else
                    {
                        discount = Math.Round((subtotal * coupon.DiscountValue) / 100m, 2);
                        if (coupon.MaxDiscountAmountPkr.HasValue && discount > coupon.MaxDiscountAmountPkr.Value)
                        {
                            discount = coupon.MaxDiscountAmountPkr.Value;
                        }
                    }
                    discount = Math.Min(discount, subtotal);
                }
            }

            return new CartPageViewModel
            {
                Items = itemVms,
                AppliedCouponCode = discount > 0 ? cart.AppliedCouponCode : null,
                SubtotalPkr = subtotal,
                ShippingFeePkr = shipping,
                CouponDiscountPkr = discount,
                GrandTotalPkr = Math.Max(0m, subtotal + shipping - discount),
                FreeShippingThresholdPkr = freeThreshold,
                AmountRemainingForFreeShippingPkr = subtotal >= freeThreshold ? 0m : (freeThreshold - subtotal)
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}