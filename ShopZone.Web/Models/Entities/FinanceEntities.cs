using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class PaymentTransaction : BaseEntity
    {
        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [Required]
        [StringLength(100)]
        public string TransactionReference { get; set; }

        public PaymentMethodType PaymentMethod { get; set; }

        [StringLength(80)]
        public string GatewayName { get; set; } // e.g., COD, Stripe, PayFast, JazzCash

        public decimal AmountPkr { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public string GatewayRawResponse { get; set; }

        public DateTime? PaidAt { get; set; }
    }

    public class CommissionRule : BaseEntity
    {
        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        public int? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public int? SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        public decimal CommissionRatePercent { get; set; }

        public decimal FixedFeePkr { get; set; } = 0m;

        public bool IsActive { get; set; } = true;
    }

    public class SellerPayout : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string PayoutReference { get; set; }

        [Required]
        public int SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        public decimal AmountPkr { get; set; }

        public PayoutStatus Status { get; set; } = PayoutStatus.Pending;

        [StringLength(150)]
        public string BankNameSnapshot { get; set; }

        [StringLength(50)]
        public string AccountNumberSnapshot { get; set; }

        [StringLength(100)]
        public string BankTransferReference { get; set; }

        [StringLength(500)]
        public string AdminNotes { get; set; }

        public DateTime? ProcessedAt { get; set; }
    }

    public class FinancialLedgerEntry : BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string EntryType { get; set; } // OrderCredit, CommissionDeduction, RefundDebit, SellerPayout

        public int? SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        public int? OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        public int? SellerPayoutId { get; set; }

        [ForeignKey("SellerPayoutId")]
        public virtual SellerPayout SellerPayout { get; set; }

        public decimal CreditPkr { get; set; } = 0m;

        public decimal DebitPkr { get; set; } = 0m;

        public decimal RunningBalancePkr { get; set; } = 0m;

        [Required]
        [StringLength(300)]
        public string Description { get; set; }
    }
}