using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class Product : BaseEntity
    {
        [Required]
        [StringLength(250)]
        public string Name { get; set; }

        [Required]
        [StringLength(270)]
        public string Slug { get; set; }

        [Required]
        [StringLength(64)]
        public string MasterSku { get; set; }

        [StringLength(64)]
        public string Barcode { get; set; } // EAN / UPC

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public int? BrandId { get; set; }

        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        public string FullDescription { get; set; }

        // JSON or structured HTML specifications table
        public string SpecificationsJson { get; set; }

        [StringLength(255)]
        public string VideoUrl { get; set; }

        [StringLength(500)]
        public string Tags { get; set; }

        // Reference MSRP / Catalogue Base Price in PKR (actual checkout prices come from SellerOffers)
        public decimal BasePricePkr { get; set; }

        public decimal? WeightKg { get; set; }

        public ProductStatus Status { get; set; } = ProductStatus.Active;

        public bool IsFeatured { get; set; } = false;

        public bool IsTrending { get; set; } = false;

        public decimal AverageRating { get; set; } = 0m;

        public int ReviewCount { get; set; } = 0;

        public int TotalSoldCount { get; set; } = 0;

        // SEO
        [StringLength(160)]
        public string MetaTitle { get; set; }

        [StringLength(320)]
        public string MetaDescription { get; set; }

        [StringLength(255)]
        public string CanonicalUrl { get; set; }

        public virtual ICollection<ProductImage> Images { get; set; } = new HashSet<ProductImage>();
        public virtual ICollection<ProductVariant> Variants { get; set; } = new HashSet<ProductVariant>();
        public virtual ICollection<ProductAttributeValue> AttributeValues { get; set; } = new HashSet<ProductAttributeValue>();
        public virtual ICollection<SellerOffer> SellerOffers { get; set; } = new HashSet<SellerOffer>();
    }
}