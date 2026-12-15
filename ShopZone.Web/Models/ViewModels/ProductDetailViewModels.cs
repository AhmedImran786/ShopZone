using System.Collections.Generic;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class SellerOfferDetailViewModel
    {
        public int OfferId { get; set; }
        public int SellerId { get; set; }
        public string SellerName { get; set; }
        public string SellerSlug { get; set; }
        public bool IsPlatformOwned { get; set; }
        public decimal SellerRating { get; set; }
        public int SellerTotalReviews { get; set; }
        public string SellerCity { get; set; }

        public int? VariantId { get; set; }
        public string VariantTitle { get; set; }
        public OfferCondition Condition { get; set; }

        public decimal RegularPricePkr { get; set; }
        public decimal EffectivePricePkr { get; set; }
        public int DiscountPercent { get; set; }
        public bool IsExpressFulfilled { get; set; }
        public int EstimatedDeliveryMinDays { get; set; }
        public int EstimatedDeliveryMaxDays { get; set; }
        public bool FreeShipping { get; set; }
        public decimal ShippingFeePkr { get; set; }
        public string WarrantyInfo { get; set; }
        public int AvailableStock { get; set; }
        public int MaxOrderQuantity { get; set; }
        public bool IsBuyBoxWinner { get; set; }
    }

    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public SellerOfferDetailViewModel SelectedOffer { get; set; }
        public List<SellerOfferDetailViewModel> AllOffers { get; set; } = new List<SellerOfferDetailViewModel>();
        public List<ProductImage> Images { get; set; } = new List<ProductImage>();
        public List<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
        public List<ProductAttributeValue> Specifications { get; set; } = new List<ProductAttributeValue>();
        public List<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        public List<ProductQuestion> Questions { get; set; } = new List<ProductQuestion>();
        public List<ProductCardViewModel> RelatedProducts { get; set; } = new List<ProductCardViewModel>();
        public bool IsInWishlist { get; set; }
        public string DeliveryCity { get; set; }
    }
}