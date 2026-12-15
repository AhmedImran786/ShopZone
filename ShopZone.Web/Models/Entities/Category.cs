using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class Category : BaseEntity
    {
        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        [Required]
        [StringLength(140)]
        public string Slug { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public int? ParentCategoryId { get; set; }

        [ForeignKey("ParentCategoryId")]
        public virtual Category ParentCategory { get; set; }

        [StringLength(100)]
        public string IconClass { get; set; } // e.g., "bi bi-phone"

        [StringLength(255)]
        public string ImageUrl { get; set; }

        [StringLength(255)]
        public string BannerImageUrl { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public bool ShowInMegaMenu { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        // Default commission percentage for this category
        public decimal DefaultCommissionRate { get; set; } = 10.00m;

        [StringLength(160)]
        public string MetaTitle { get; set; }

        [StringLength(320)]
        public string MetaDescription { get; set; }

        public virtual ICollection<Category> SubCategories { get; set; } = new HashSet<Category>();
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}