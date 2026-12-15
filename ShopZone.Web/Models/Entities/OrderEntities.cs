using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class Order : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string OrderNumber { get; set; } // e.g., "SZ-20261215-0001"

        // Null allowed for Guest Checkout
        [StringLength(128)]
        public string CustomerUserId { get; set; }

        [ForeignKey("CustomerUserId")]
        public virtual ApplicationUser CustomerUser { get; set; }

        [Required]
        [StringLength(150)]
        public string CustomerEmail { get; set; }

        [Required]
        [StringLength(100)]
        public string ShippingRecipientName { get; set; }

        [Required]
        [StringLength(30)]
        public string ShippingPhone { get; set; }

        [Required]
        [StringLength(300)]
        public string ShippingAddressLine { get; set; }

        [StringLength(120)]
        public string ShippingArea { get; set; }

        [Required]
        [StringLength(100)]
        public string ShippingCity { get; set; }

        [StringLength(100)]
        public string ShippingProvince { get; set; }

        [StringLength(20)]
        public string ShippingPostalCode { get; set; }

        // Financial Totals in PKR
        public decimal SubtotalPkr { get; set; }

        public decimal ShippingTotalPkr { get; set; }

        public decimal DiscountTotalPkr { get; set; }

        public decimal TaxTotalPkr { get; set; }

        public decimal GrandTotalPkr { get; set; }

        [StringLength(50)]
        public string CouponCode { get; set; }

        public PaymentMethodType PaymentMethod { get; set; }

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

        [StringLength(500)]
        public string CustomerNotes { get; set; }

        [StringLength(500)]
        public string CancellationReason { get; set; }

        public DateTime? CancelledAt { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>();
        public virtual ICollection<Shipment> Shipments { get; set; } = new HashSet<Shipment>();
        public virtual ICollection<PaymentTransaction> Payments { get; set; } = new HashSet<PaymentTransaction>();
    }

    public class OrderItem : BaseEntity
    {
        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [Required]
        public int SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        [Required]
        public int SellerOfferId { get; set; }

        [ForeignKey("SellerOfferId")]
        public virtual SellerOffer SellerOffer { get; set; }

        public int? ShipmentId { get; set; }

        [ForeignKey("ShipmentId")]
        public virtual Shipment Shipment { get; set; }

        // Product Snapshot at time of purchase
        [Required]
        [StringLength(250)]
        public string ProductNameSnapshot { get; set; }

        [StringLength(120)]
        public string VariantTitleSnapshot { get; set; }

        [Required]
        [StringLength(64)]
        public string SkuSnapshot { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPricePkr { get; set; }

        public decimal DiscountAmountPkr { get; set; }

        public decimal LineTotalPkr { get; set; }

        // Commission & Seller Net Earnings Snapshot
        public decimal CommissionRatePercent { get; set; }

        public decimal PlatformCommissionPkr { get; set; }

        public decimal SellerNetEarningsPkr { get; set; }

        public OrderStatus ItemStatus { get; set; } = OrderStatus.Pending;
    }

    public class Shipment : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string ShipmentNumber { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [Required]
        public int SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        [StringLength(100)]
        public string CourierName { get; set; } // e.g., TCS, Leopards, M&P, ShopZone Express

        [StringLength(100)]
        public string TrackingNumber { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public DateTime? ShippedAt { get; set; }

        public DateTime? DeliveredAt { get; set; }

        [StringLength(300)]
        public string DeliveryNotes { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>();
    }

    public class ReturnRequest : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string ReturnNumber { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [Required]
        public int OrderItemId { get; set; }

        [ForeignKey("OrderItemId")]
        public virtual OrderItem OrderItem { get; set; }

        [Required]
        public int SellerId { get; set; }

        [ForeignKey("SellerId")]
        public virtual Seller Seller { get; set; }

        public int Quantity { get; set; }

        [Required]
        [StringLength(150)]
        public string Reason { get; set; }

        [StringLength(1000)]
        public string Comments { get; set; }

        [StringLength(255)]
        public string EvidenceImageUrl { get; set; }

        [Required]
        [StringLength(40)]
        public string Status { get; set; } = "Requested"; // Requested, Approved, Rejected, ItemReceived, Refunded

        [StringLength(500)]
        public string AdminOrSellerNotes { get; set; }

        public decimal RefundAmountPkr { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }
}