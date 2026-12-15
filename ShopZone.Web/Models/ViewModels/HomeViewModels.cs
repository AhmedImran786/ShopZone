using System.Collections.Generic;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class ProductCardViewModel
    {
        public int ProductId { get; set; }
        public int BuyBoxOfferId { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string CategoryName { get; set; }
        public string BrandName { get; set; }
        public string PrimaryImageUrl { get; set; }
        public decimal RegularPricePkr { get; set; }
        public decimal EffectivePricePkr { get; set; }
        public int DiscountPercent { get; set; }
        public bool IsExpress { get; set; }
        public string SellerName { get; set; }
        public int TotalOfferCount { get; set; }
        public decimal LowestOfferPricePkr { get; set; }
        public decimal AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public bool InStock { get; set; }
    }

    public class HomepageSectionBlockViewModel
    {
        public string Title { get; set; }
        public string SectionKey { get; set; }
        public List<ProductCardViewModel> Products { get; set; } = new List<ProductCardViewModel>();
    }

    public class HomeIndexViewModel
    {
        public List<Banner> HeroBanners { get; set; } = new List<Banner>();
        public List<Category> FeaturedCategories { get; set; } = new List<Category>();
        public List<HomepageSectionBlockViewModel> Sections { get; set; } = new List<HomepageSectionBlockViewModel>();
        public List<Brand> FeaturedBrands { get; set; } = new List<Brand>();
        public List<Seller> FeaturedSellers { get; set; } = new List<Seller>();
        public List<ProductCardViewModel> RecentlyViewedProducts { get; set; } = new List<ProductCardViewModel>();
    }
}