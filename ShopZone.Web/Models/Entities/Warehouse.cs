using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class Warehouse : BaseEntity
    {
        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        [Required]
        [StringLength(30)]
        public string Code { get; set; } // e.g., "KHI-HUB-01", "LHR-HUB-01"

        // Null = ShopZone Central Warehouse; Non-null = Seller-owned warehouse
        public int? SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        [Required]
        [StringLength(300)]
        public string Address { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string Province { get; set; }

        [StringLength(30)]
        public string ContactPhone { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new HashSet<InventoryItem>();
    }
}