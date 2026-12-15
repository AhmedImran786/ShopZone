using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class ProductAttribute : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } // e.g., "RAM", "Screen Size", "Material", "Warranty"

        [StringLength(50)]
        public string Unit { get; set; } // e.g., "GB", "Inches"

        public bool IsFilterable { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        public virtual ICollection<ProductAttributeValue> Values { get; set; } = new HashSet<ProductAttributeValue>();
    }

    public class ProductAttributeValue : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [Required]
        public int ProductAttributeId { get; set; }

        [ForeignKey("ProductAttributeId")]
        public virtual ProductAttribute ProductAttribute { get; set; }

        [Required]
        [StringLength(200)]
        public string Value { get; set; }
    }
}