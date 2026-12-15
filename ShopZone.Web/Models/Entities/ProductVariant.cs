using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class ProductVariant : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [Required]
        [StringLength(64)]
        public string VariantSku { get; set; }

        [StringLength(64)]
        public string Barcode { get; set; }

        [StringLength(60)]
        public string ColorName { get; set; }

        [StringLength(20)]
        public string ColorHex { get; set; }

        [StringLength(60)]
        public string SizeName { get; set; }

        [StringLength(120)]
        public string VariantTitle { get; set; } // e.g., "Titanium Black - 256GB"

        public bool IsActive { get; set; } = true;

        public virtual ICollection<SellerOffer> SellerOffers { get; set; } = new HashSet<SellerOffer>();
    }
}