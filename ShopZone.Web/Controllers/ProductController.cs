using System;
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
    public class ProductController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Product/Details/{slug}?offerId=12
        public ActionResult Details(string slug, int? offerId)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return RedirectToAction("Index", "Catalog");
            }

            var product = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.Variants)
                .Include(p => p.AttributeValues.Select(av => av.ProductAttribute))
                .Include(p => p.SellerOffers.Select(o => o.Seller))
                .Include(p => p.SellerOffers.Select(o => o.ProductVariant))
                .Include(p => p.SellerOffers.Select(o => o.InventoryItems))
                .FirstOrDefault(p => !p.IsDeleted && p.Status == ProductStatus.Active && p.Slug == slug);

            if (product == null)
            {
                return HttpNotFound("Product not found.");
            }

            // Map all active offers
            var allOffers = product.SellerOffers
                .Where(o => !o.IsDeleted && o.IsActive)
                .OrderByDescending(o => o.IsBuyBoxWinner)
                .ThenBy(o => o.EffectivePricePkr)
                .Select(o =>
                {
                    int stock = o.InventoryItems.Where(i => !i.IsDeleted).Sum(i => i.QuantityOnHand - i.ReservedQuantity);
                    int disc = (o.RegularPricePkr > 0 && o.EffectivePricePkr < o.RegularPricePkr)
                        ? (int)Math.Round(((o.RegularPricePkr - o.EffectivePricePkr) / o.RegularPricePkr) * 100m)
                        : 0;

                    return new SellerOfferDetailViewModel
                    {
                        OfferId = o.Id,
                        SellerId = o.SellerId,
                        SellerName = o.Seller != null ? o.Seller.StoreName : "ShopZone",
                        SellerSlug = o.Seller != null ? o.Seller.StoreSlug : "shopzone-express",
                        IsPlatformOwned = o.Seller != null && o.Seller.IsPlatformOwned,
                        SellerRating = o.Seller != null ? o.Seller.RatingAverage : 5.0m,
                        SellerTotalReviews = o.Seller != null ? o.Seller.TotalReviews : 0,
                        SellerCity = o.Seller != null ? o.Seller.City : "Karachi",
                        VariantId = o.ProductVariantId,
                        VariantTitle = o.ProductVariant != null ? o.ProductVariant.VariantTitle : null,
                        Condition = o.Condition,
                        RegularPricePkr = o.RegularPricePkr,
                        EffectivePricePkr = o.EffectivePricePkr,
                        DiscountPercent = disc,
                        IsExpressFulfilled = o.IsExpressFulfilled,
                        EstimatedDeliveryMinDays = o.EstimatedDeliveryMinDays,
                        EstimatedDeliveryMaxDays = o.EstimatedDeliveryMaxDays,
                        FreeShipping = o.FreeShipping,
                        ShippingFeePkr = o.ShippingFeePkr,
                        WarrantyInfo = o.WarrantyInfo,
                        AvailableStock = stock,
                        MaxOrderQuantity = Math.Min(o.MaxOrderQuantity, Math.Max(stock, 0)),
                        IsBuyBoxWinner = o.IsBuyBoxWinner
                    };
                })
                .ToList();

            var selectedOffer = (offerId.HasValue
                ? allOffers.FirstOrDefault(o => o.OfferId == offerId.Value)
                : null) ?? allOffers.FirstOrDefault();

            // Log Recently Viewed Product
            string userId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            string guestToken = GetOrCreateGuestToken();

            _db.ProductViewLogs.Add(new ProductViewLog
            {
                UserId = userId,
                GuestToken = guestToken,
                ProductId = product.Id,
                ViewedAt = DateTime.UtcNow
            });
            _db.SaveChanges();

            bool isInWishlist = !string.IsNullOrEmpty(userId) &&
                                _db.WishlistItems.Any(w => w.UserId == userId && w.ProductId == product.Id && !w.IsDeleted);

            var reviews = _db.ProductReviews
                .Include(r => r.User)
                .Where(r => r.ProductId == product.Id && !r.IsDeleted && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            var questions = _db.ProductQuestions
                .Include(q => q.AskedByUser)
                .Where(q => q.ProductId == product.Id && !q.IsDeleted && q.IsPublished)
                .OrderByDescending(q => q.CreatedAt)
                .ToList();

            var relatedProducts = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.SellerOffers.Select(o => o.Seller))
                .Include(p => p.SellerOffers.Select(o => o.InventoryItems))
                .Where(p => !p.IsDeleted && p.Status == ProductStatus.Active &&
                            p.CategoryId == product.CategoryId && p.Id != product.Id &&
                            p.SellerOffers.Any(o => !o.IsDeleted && o.IsActive))
                .OrderByDescending(p => p.TotalSoldCount)
                .Take(4)
                .ToList()
                .Select(HomeController.MapToProductCard)
                .ToList();

            var cityCookie = Request.Cookies["SZ_DeliveryCity"];
            string deliveryCity = (cityCookie != null && !string.IsNullOrWhiteSpace(cityCookie.Value))
                ? HttpUtility.UrlDecode(cityCookie.Value)
                : "Karachi";

            var vm = new ProductDetailsViewModel
            {
                Product = product,
                SelectedOffer = selectedOffer,
                AllOffers = allOffers,
                Images = product.Images.Where(i => !i.IsDeleted).OrderByDescending(i => i.IsPrimary).ThenBy(i => i.DisplayOrder).ToList(),
                Variants = product.Variants.Where(v => !v.IsDeleted && v.IsActive).ToList(),
                Specifications = product.AttributeValues.Where(av => !av.IsDeleted).ToList(),
                Reviews = reviews,
                Questions = questions,
                RelatedProducts = relatedProducts,
                IsInWishlist = isInWishlist,
                DeliveryCity = deliveryCity
            };

            return View(vm);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitReview(int productId, string slug, int rating, string title, string comment)
        {
            if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
            {
                TempData["ErrorMessage"] = "Please provide a valid star rating (1–5) and review comment.";
                return RedirectToAction("Details", new { slug });
            }

            var userId = User.Identity.GetUserId();
            var product = _db.Products.FirstOrDefault(p => p.Id == productId && !p.IsDeleted);
            if (product == null) return HttpNotFound();

            bool isVerified = _db.OrderItems.Any(oi =>
                oi.Order.CustomerUserId == userId &&
                oi.SellerOffer.ProductId == productId &&
                oi.Order.OrderStatus == OrderStatus.Delivered);

            _db.ProductReviews.Add(new ProductReview
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Title = title?.Trim(),
                Comment = comment.Trim(),
                IsVerifiedPurchase = isVerified,
                IsApproved = true
            });
            _db.SaveChanges();

            // Recalculate product rating summary
            var approvedRatings = _db.ProductReviews
                .Where(r => r.ProductId == productId && !r.IsDeleted && r.IsApproved)
                .Select(r => r.Rating)
                .ToList();

            product.ReviewCount = approvedRatings.Count;
            product.AverageRating = approvedRatings.Any() ? Math.Round((decimal)approvedRatings.Average(), 2) : 0m;
            _db.SaveChanges();

            TempData["SuccessMessage"] = "Thank you! Your review has been published.";
            return RedirectToAction("Details", new { slug });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult AskQuestion(int productId, string slug, string questionText)
        {
            if (string.IsNullOrWhiteSpace(questionText))
            {
                TempData["ErrorMessage"] = "Please enter a question before submitting.";
                return RedirectToAction("Details", new { slug });
            }

            _db.ProductQuestions.Add(new ProductQuestion
            {
                ProductId = productId,
                AskedByUserId = User.Identity.GetUserId(),
                QuestionText = questionText.Trim(),
                IsPublished = true
            });
            _db.SaveChanges();

            TempData["SuccessMessage"] = "Your question has been posted. Sellers and verified buyers will respond soon.";
            return RedirectToAction("Details", new { slug });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleWishlist(int productId, string returnUrl)
        {
            var userId = User.Identity.GetUserId();
            var existing = _db.WishlistItems.FirstOrDefault(w => w.UserId == userId && w.ProductId == productId && !w.IsDeleted);

            if (existing != null)
            {
                existing.IsDeleted = true;
                TempData["SuccessMessage"] = "Removed from your wishlist.";
            }
            else
            {
                _db.WishlistItems.Add(new WishlistItem
                {
                    UserId = userId,
                    ProductId = productId
                });
                TempData["SuccessMessage"] = "Saved to your wishlist!";
            }

            _db.SaveChanges();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        private string GetOrCreateGuestToken()
        {
            var cookie = Request.Cookies["SZ_GuestToken"];
            if (cookie != null && !string.IsNullOrWhiteSpace(cookie.Value))
            {
                return cookie.Value;
            }

            string token = Guid.NewGuid().ToString("N");
            Response.Cookies.Add(new HttpCookie("SZ_GuestToken", token)
            {
                Expires = DateTime.UtcNow.AddDays(30),
                HttpOnly = true
            });
            return token;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}