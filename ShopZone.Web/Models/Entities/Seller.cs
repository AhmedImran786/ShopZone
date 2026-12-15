using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class Seller : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [Required]
        [StringLength(150)]
        public string StoreName { get; set; }

        [Required]
        [StringLength(160)]
        public string StoreSlug { get; set; }

        [Required]
        [StringLength(200)]
        public string LegalBusinessName { get; set; }

        [StringLength(50)]
        public string TaxRegistrationNumber { get; set; } // NTN / STRN in Pakistan

        [Required]
        [StringLength(150)]
        public string ContactEmail { get; set; }

        [Required]
        [StringLength(30)]
        public string ContactPhone { get; set; }

        [Required]
        [StringLength(300)]
        public string BusinessAddress { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string Province { get; set; }

        [StringLength(255)]
        public string StoreLogoUrl { get; set; }

        [StringLength(255)]
        public string StoreBannerUrl { get; set; }

        [StringLength(1000)]
        public string StoreDescription { get; set; }

        // Bank Payout Details
        [StringLength(150)]
        public string BankName { get; set; }

        [StringLength(150)]
        public string AccountTitle { get; set; }

        [StringLength(50)]
        public string AccountNumber { get; set; }

        [StringLength(50)]
        public string Iban { get; set; }

        // Hybrid Marketplace Flag (true = ShopZone's own retail store)
        public bool IsPlatformOwned { get; set; } = false;

        public SellerApprovalStatus ApprovalStatus { get; set; } = SellerApprovalStatus.Pending;

        [StringLength(500)]
        public string RejectionReason { get; set; }

        public DateTime? ApprovedAt { get; set; }

        // Seller-specific default commission override (null = use category/platform rule)
        public decimal? CustomCommissionRate { get; set; }

        public decimal RatingAverage { get; set; } = 0m;
        public int TotalReviews { get; set; } = 0;
        public bool IsFeatured { get; set; } = false;

        public virtual ICollection<SellerDocument> Documents { get; set; } = new HashSet<SellerDocument>();
        public virtual ICollection<SellerOffer> Offers { get; set; } = new HashSet<SellerOffer>();
        public virtual ICollection<Warehouse> Warehouses { get; set; } = new HashSet<Warehouse>();
    }
}