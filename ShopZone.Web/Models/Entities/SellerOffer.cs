using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class SellerOffer : BaseEntity
    {
        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public int? ProductVariantId { get; set; }

        [ForeignKey("ProductVariantId")]
        public virtual ProductVariant ProductVariant { get; set; }

        [Required]
        public int SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        [Required]
        [StringLength(64)]
        public string SellerSku { get; set; }

        public OfferCondition Condition { get; set; } = OfferCondition.New;

        // Pricing in PKR
        public decimal RegularPricePkr { get; set; }

        public decimal? SalePricePkr { get; set; }

        public DateTime? SaleStartDate { get; set; }

        public DateTime? SaleEndDate { get; set; }

        // Helper calculated property (not mapped to DB)
        [NotMapped]
        public decimal EffectivePricePkr
        {
            get
            {
                var now = DateTime.UtcNow;
                if (SalePricePkr.HasValue && SalePricePkr.Value > 0 &&
                    (!SaleStartDate.HasValue || SaleStartDate.Value <= now) &&
                    (!SaleEndDate.HasValue || SaleEndDate.Value >= now))
                {
                    return SalePricePkr.Value;
                }
                return RegularPricePkr;
            }
        }

        // Fulfilment & Delivery SLA
        public bool IsExpressFulfilled { get; set; } = false; // Noon-style "Express" badge

        public int EstimatedDeliveryMinDays { get; set; } = 2;

        public int EstimatedDeliveryMaxDays { get; set; } = 4;

        public decimal ShippingFeePkr { get; set; } = 0m;

        public bool FreeShipping { get; set; } = false;

        [StringLength(200)]
        public string WarrantyInfo { get; set; }

        public int MaxOrderQuantity { get; set; } = 10;

        public bool IsActive { get; set; } = true;

        public bool IsBuyBoxWinner { get; set; } = false;

        public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new HashSet<InventoryItem>();
    }
}