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
    public class HomeController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        public ActionResult Index()
        {
            var now = DateTime.UtcNow;

            var model = new HomeIndexViewModel
            {
                HeroBanners = _db.Banners
                    .Where(b => !b.IsDeleted && b.IsActive && b.PlacementZone == "HeroSlider" &&
                                (!b.StartDate.HasValue || b.StartDate <= now) &&
                                (!b.EndDate.HasValue || b.EndDate >= now))
                    .OrderBy(b => b.DisplayOrder)
                    .ToList(),

                FeaturedCategories = _db.Categories
                    .Where(c => !c.IsDeleted && c.IsActive && c.IsFeatured)
                    .OrderBy(c => c.DisplayOrder)
                    .Take(8)
                    .ToList(),

                FeaturedBrands = _db.Brands
                    .Where(b => !b.IsDeleted && b.IsActive && b.IsFeatured)
                    .OrderBy(b => b.DisplayOrder)
                    .Take(6)
                    .ToList(),

                FeaturedSellers = _db.Sellers
                    .Where(s => !s.IsDeleted && s.ApprovalStatus == SellerApprovalStatus.Approved && s.IsFeatured)
                    .OrderByDescending(s => s.IsPlatformOwned)
                    .ThenByDescending(s => s.RatingAverage)
                    .Take(4)
                    .ToList()
            };

            // Load active products with their offers, images, brand, category & inventory
            var activeProducts = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.SellerOffers.Select(o => o.Seller))
                .Include(p => p.SellerOffers.Select(o => o.InventoryItems))
                .Where(p => !p.IsDeleted && p.Status == ProductStatus.Active && p.SellerOffers.Any(o => !o.IsDeleted && o.IsActive))
                .ToList();

            var configuredSections = _db.HomepageSections
                .Where(s => !s.IsDeleted && s.IsVisible)
                .OrderBy(s => s.DisplayOrder)
                .ToList();

            foreach (var sec in configuredSections)
            {
                IEnumerable<Product> query = activeProducts;

                switch (sec.SectionKey)
                {
                    case "FlashSales":
                        query = activeProducts
                            .Where(p => p.SellerOffers.Any(o => o.IsActive && o.SalePricePkr.HasValue && o.SalePricePkr < o.RegularPricePkr))
                            .OrderByDescending(p => p.TotalSoldCount);
                        break;

                    case "TodaysDeals":
                        query = activeProducts
                            .OrderByDescending(p => p.IsFeatured)
                            .ThenByDescending(p => p.CreatedAt);
                        break;

                    case "BestSellers":
                        query = activeProducts.OrderByDescending(p => p.TotalSoldCount);
                        break;

                    case "Trending":
                        query = activeProducts
                            .Where(p => p.IsTrending)
                            .OrderByDescending(p => p.AverageRating);
                        break;

                    case "NewArrivals":
                    default:
                        query = activeProducts.OrderByDescending(p => p.CreatedAt);
                        break;
                }

                var cards = query.Take(sec.MaxItemsToShow).Select(MapToProductCard).ToList();
                if (cards.Any())
                {
                    model.Sections.Add(new HomepageSectionBlockViewModel
                    {
                        Title = sec.Title,
                        SectionKey = sec.SectionKey,
                        Products = cards
                    });
                }
            }

            // Recently Viewed Products (for authenticated users or guest token)
            var userId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null;
            var guestToken = Request.Cookies["SZ_GuestToken"]?.Value;

            if (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(guestToken))
            {
                var recentIds = _db.ProductViewLogs
                    .Where(v => (!string.IsNullOrEmpty(userId) && v.UserId == userId) ||
                                (!string.IsNullOrEmpty(guestToken) && v.GuestToken == guestToken))
                    .OrderByDescending(v => v.ViewedAt)
                    .Select(v => v.ProductId)
                    .Distinct()
                    .Take(4)
                    .ToList();

                model.RecentlyViewedProducts = activeProducts
                    .Where(p => recentIds.Contains(p.Id))
                    .Select(MapToProductCard)
                    .ToList();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubscribeNewsletter(string email)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                TempData["SuccessMessage"] = $"Thank you! {email.Trim()} has been subscribed to ShopZone Pakistan exclusive PKR deals.";
            }
            return RedirectToAction("Index");
        }

        public static ProductCardViewModel MapToProductCard(Product p)
        {
            var activeOffers = p.SellerOffers
                .Where(o => !o.IsDeleted && o.IsActive)
                .OrderByDescending(o => o.IsBuyBoxWinner)
                .ThenBy(o => o.EffectivePricePkr)
                .ToList();

            var buyBox = activeOffers.FirstOrDefault();
            var primaryImg = p.Images.FirstOrDefault(i => i.IsPrimary && !i.IsDeleted)
                             ?? p.Images.FirstOrDefault(i => !i.IsDeleted);

            decimal regPrice = buyBox != null ? buyBox.RegularPricePkr : p.BasePricePkr;
            decimal effPrice = buyBox != null ? buyBox.EffectivePricePkr : p.BasePricePkr;
            int discountPct = (regPrice > 0 && effPrice < regPrice)
                ? (int)Math.Round(((regPrice - effPrice) / regPrice) * 100m)
                : 0;

            int availableStock = buyBox != null
                ? buyBox.InventoryItems.Where(i => !i.IsDeleted).Sum(i => i.QuantityOnHand - i.ReservedQuantity)
                : 0;

            return new ProductCardViewModel
            {
                ProductId = p.Id,
                BuyBoxOfferId = buyBox != null ? buyBox.Id : 0,
                Name = p.Name,
                Slug = p.Slug,
                CategoryName = p.Category != null ? p.Category.Name : "General",
                BrandName = p.Brand != null ? p.Brand.Name : null,
                PrimaryImageUrl = primaryImg != null ? primaryImg.ImageUrl : null,
                RegularPricePkr = regPrice,
                EffectivePricePkr = effPrice,
                DiscountPercent = discountPct,
                IsExpress = buyBox != null && buyBox.IsExpressFulfilled,
                SellerName = buyBox != null && buyBox.Seller != null ? buyBox.Seller.StoreName : "ShopZone",
                TotalOfferCount = activeOffers.Count,
                LowestOfferPricePkr = activeOffers.Any() ? activeOffers.Min(o => o.EffectivePricePkr) : effPrice,
                AverageRating = p.AverageRating,
                ReviewCount = p.ReviewCount,
                InStock = availableStock > 0
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}