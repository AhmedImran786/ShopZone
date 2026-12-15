using System.Collections.Generic;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class CatalogFilterInput
    {
        public string q { get; set; }
        public string categorySlug { get; set; }
        public string brandSlug { get; set; }
        public decimal? minPrice { get; set; }
        public decimal? maxPrice { get; set; }
        public int? minRating { get; set; }
        public bool expressOnly { get; set; }
        public bool dealsOnly { get; set; }
        public string sortBy { get; set; } = "featured"; // featured, price_asc, price_desc, best_selling, rating, newest
        public int page { get; set; } = 1;
    }

    public class CatalogIndexViewModel
    {
        public string PageTitle { get; set; }
        public string MetaDescription { get; set; }
        public Category ActiveCategory { get; set; }
        public Brand ActiveBrand { get; set; }
        public CatalogFilterInput Filter { get; set; } = new CatalogFilterInput();

        public List<Category> SidebarCategories { get; set; } = new List<Category>();
        public List<Brand> SidebarBrands { get; set; } = new List<Brand>();
        public List<ProductCardViewModel> Products { get; set; } = new List<ProductCardViewModel>();

        public int TotalItems { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; } = 12;
        public int TotalPages { get; set; }
    }

    public class ProductCompareViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
    }
}