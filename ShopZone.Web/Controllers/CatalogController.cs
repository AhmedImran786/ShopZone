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
    public class CatalogController : Controller
    {
        private readonly ShopZoneDbContext _db = new ShopZoneDbContext();

        // GET: /Catalog
        public ActionResult Index(CatalogFilterInput filter)
        {
            if (filter == null) filter = new CatalogFilterInput();
            if (filter.page < 1) filter.page = 1;

            return BuildCatalogView(filter);
        }

        // GET: /Catalog/Category/{slug}
        public ActionResult Category(string slug, CatalogFilterInput filter)
        {
            if (filter == null) filter = new CatalogFilterInput();
            if (filter.page < 1) filter.page = 1;
            filter.categorySlug = slug;

            return BuildCatalogView(filter);
        }

        // GET: /Catalog/Compare?ids=1,2,3
        public ActionResult Compare(string ids)
        {
            var idList = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                foreach (var part in ids.Split(','))
                {
                    if (int.TryParse(part.Trim(), out int parsedId) && !idList.Contains(parsedId))
                    {
                        idList.Add(parsedId);
                    }
                }
            }

            var products = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.AttributeValues.Select(av => av.ProductAttribute))
                .Include(p => p.SellerOffers.Select(o => o.Seller))
                .Where(p => !p.IsDeleted && p.Status == ProductStatus.Active && idList.Contains(p.Id))
                .Take(4)
                .ToList();

            return View(new ProductCompareViewModel { Products = products });
        }

        private ActionResult BuildCatalogView(CatalogFilterInput filter)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Include(p => p.SellerOffers.Select(o => o.Seller))
                .Include(p => p.SellerOffers.Select(o => o.InventoryItems))
                .Where(p => !p.IsDeleted && p.Status == ProductStatus.Active &&
                            p.SellerOffers.Any(o => !o.IsDeleted && o.IsActive));

            Category activeCategory = null;
            Brand activeBrand = null;

            // 1. Category Filter (includes child subcategories if a parent category is selected)
            if (!string.IsNullOrWhiteSpace(filter.categorySlug))
            {
                activeCategory = _db.Categories
                    .Include(c => c.SubCategories)
                    .FirstOrDefault(c => !c.IsDeleted && c.IsActive && c.Slug == filter.categorySlug);

                if (activeCategory != null)
                {
                    var catIds = new List<int> { activeCategory.Id };
                    if (activeCategory.SubCategories != null && activeCategory.SubCategories.Any())
                    {
                        catIds.AddRange(activeCategory.SubCategories.Where(sc => !sc.IsDeleted).Select(sc => sc.Id));
                    }
                    query = query.Where(p => catIds.Contains(p.CategoryId));
                }
            }

            // 2. Brand Filter
            if (!string.IsNullOrWhiteSpace(filter.brandSlug))
            {
                activeBrand = _db.Brands.FirstOrDefault(b => !b.IsDeleted && b.IsActive && b.Slug == filter.brandSlug);
                if (activeBrand != null)
                {
                    query = query.Where(p => p.BrandId == activeBrand.Id);
                }
            }

            // 3. Search Query (Name, SKU, Brand, Category, Tags)
            if (!string.IsNullOrWhiteSpace(filter.q))
            {
                var term = filter.q.Trim();
                query = query.Where(p =>
                    p.Name.Contains(term) ||
                    p.MasterSku.Contains(term) ||
                    (p.Tags != null && p.Tags.Contains(term)) ||
                    (p.Brand != null && p.Brand.Name.Contains(term)) ||
                    (p.Category != null && p.Category.Name.Contains(term)));
            }

            // 4. Rating Filter
            if (filter.minRating.HasValue && filter.minRating.Value > 0)
            {
                query = query.Where(p => p.AverageRating >= filter.minRating.Value);
            }

            // 5. Express Only Filter
            if (filter.expressOnly)
            {
                query = query.Where(p => p.SellerOffers.Any(o => !o.IsDeleted && o.IsActive && o.IsExpressFulfilled));
            }

            // 6. Deals Only Filter
            if (filter.dealsOnly)
            {
                query = query.Where(p => p.SellerOffers.Any(o => !o.IsDeleted && o.IsActive && o.SalePricePkr.HasValue && o.SalePricePkr < o.RegularPricePkr));
            }

            // Materialize for PKR effective price filtering & sorting
            var matchedProducts = query.ToList();

            if (filter.minPrice.HasValue)
            {
                matchedProducts = matchedProducts
                    .Where(p => GetEffectiveMinPrice(p) >= filter.minPrice.Value)
                    .ToList();
            }

            if (filter.maxPrice.HasValue)
            {
                matchedProducts = matchedProducts
                    .Where(p => GetEffectiveMinPrice(p) <= filter.maxPrice.Value)
                    .ToList();
            }

            // Log search queries for analytics
            if (!string.IsNullOrWhiteSpace(filter.q) && filter.page == 1)
            {
                _db.SearchLogs.Add(new SearchLog
                {
                    UserId = User.Identity.IsAuthenticated ? User.Identity.GetUserId() : null,
                    SearchTerm = filter.q.Trim(),
                    ResultCount = matchedProducts.Count
                });
                _db.SaveChanges();
            }

            // Sorting
            switch (filter.sortBy)
            {
                case "price_asc":
                    matchedProducts = matchedProducts.OrderBy(GetEffectiveMinPrice).ToList();
                    break;
                case "price_desc":
                    matchedProducts = matchedProducts.OrderByDescending(GetEffectiveMinPrice).ToList();
                    break;
                case "best_selling":
                    matchedProducts = matchedProducts.OrderByDescending(p => p.TotalSoldCount).ToList();
                    break;
                case "rating":
                    matchedProducts = matchedProducts.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.ReviewCount).ToList();
                    break;
                case "newest":
                    matchedProducts = matchedProducts.OrderByDescending(p => p.CreatedAt).ToList();
                    break;
                case "featured":
                default:
                    matchedProducts = matchedProducts
                        .OrderByDescending(p => p.IsFeatured)
                        .ThenByDescending(p => p.TotalSoldCount)
                        .ToList();
                    break;
            }

            int pageSize = 12;
            int totalItems = matchedProducts.Count;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages > 0 && filter.page > totalPages) filter.page = totalPages;

            var pagedCards = matchedProducts
                .Skip((filter.page - 1) * pageSize)
                .Take(pageSize)
                .Select(HomeController.MapToProductCard)
                .ToList();

            string pageTitle = "All Products";
            if (!string.IsNullOrWhiteSpace(filter.q))
                pageTitle = $"Search results for \"{filter.q}\"";
            else if (activeCategory != null)
                pageTitle = activeCategory.Name;
            else if (activeBrand != null)
                pageTitle = $"{activeBrand.Name} Official Store";
            else if (filter.dealsOnly)
                pageTitle = "Flash Deals & Today's Offers";

            var vm = new CatalogIndexViewModel
            {
                PageTitle = pageTitle,
                MetaDescription = activeCategory?.MetaDescription ?? $"Shop {pageTitle} online in Pakistan at best PKR prices on ShopZone.",
                ActiveCategory = activeCategory,
                ActiveBrand = activeBrand,
                Filter = filter,
                SidebarCategories = _db.Categories
                    .Include(c => c.SubCategories)
                    .Where(c => !c.IsDeleted && c.IsActive && c.ParentCategoryId == null)
                    .OrderBy(c => c.DisplayOrder)
                    .ToList(),
                SidebarBrands = _db.Brands
                    .Where(b => !b.IsDeleted && b.IsActive)
                    .OrderBy(b => b.Name)
                    .ToList(),
                Products = pagedCards,
                TotalItems = totalItems,
                CurrentPage = filter.page,
                PageSize = pageSize,
                TotalPages = totalPages
            };

            return View("Index", vm);
        }

        private static decimal GetEffectiveMinPrice(Product p)
        {
            var offers = p.SellerOffers.Where(o => !o.IsDeleted && o.IsActive).ToList();
            return offers.Any() ? offers.Min(o => o.EffectivePricePkr) : p.BasePricePkr;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}