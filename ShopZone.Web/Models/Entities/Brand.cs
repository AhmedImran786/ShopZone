using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShopZone.Web.Models.Entities
{
    public class Brand : BaseEntity
    {
        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        [Required]
        [StringLength(140)]
        public string Slug { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(255)]
        public string LogoUrl { get; set; }

        public bool IsFeatured { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        [StringLength(160)]
        public string MetaTitle { get; set; }

        [StringLength(320)]
        public string MetaDescription { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}