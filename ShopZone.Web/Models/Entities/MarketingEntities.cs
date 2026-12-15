using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class Coupon : BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        public DiscountType DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal MinimumOrderAmountPkr { get; set; } = 0m;

        public decimal? MaxDiscountAmountPkr { get; set; }

        public int? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public int? BrandId { get; set; }

        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }

        public int? SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int? TotalUsageLimit { get; set; }

        public int PerCustomerLimit { get; set; } = 1;

        public int TimesUsed { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }

    public class FlashSaleCampaign : BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(255)]
        public string BannerUrl { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class GiftCard : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string Code { get; set; }

        public decimal InitialBalancePkr { get; set; }

        public decimal RemainingBalancePkr { get; set; }

        [StringLength(128)]
        public string AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]
        public virtual ApplicationUser AssignedToUser { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class RewardPointTransaction : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public int PointsChange { get; set; } // +earned, -redeemed

        public int BalanceAfter { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        public int? OrderId { get; set; }
    }
}