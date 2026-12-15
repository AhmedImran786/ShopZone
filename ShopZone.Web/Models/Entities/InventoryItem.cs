using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class InventoryItem : BaseEntity
    {
        [Required]
        public int SellerOfferId { get; set; }

        [ForeignKey("SellerOfferId")]
        public virtual SellerOffer SellerOffer { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [ForeignKey("WarehouseId")]
        public virtual Warehouse Warehouse { get; set; }

        public int QuantityOnHand { get; set; } = 0;

        public int ReservedQuantity { get; set; } = 0;

        public int LowStockThreshold { get; set; } = 5;

        [NotMapped]
        public int AvailableQuantity => QuantityOnHand - ReservedQuantity;

        // Optimistic concurrency token in SQL Server to prevent overselling
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }

    public class InventoryTransaction : BaseEntity
    {
        [Required]
        public int InventoryItemId { get; set; }

        [ForeignKey("InventoryItemId")]
        public virtual InventoryItem InventoryItem { get; set; }

        public StockMovementType MovementType { get; set; }

        public int QuantityChange { get; set; } // Positive or negative

        public int BalanceAfter { get; set; }

        [StringLength(100)]
        public string ReferenceNumber { get; set; } // OrderNumber or TransferNumber

        [StringLength(300)]
        public string Notes { get; set; }

        [StringLength(128)]
        public string PerformedByUserId { get; set; }
    }

    public class StockTransfer : BaseEntity
    {
        [Required]
        [StringLength(40)]
        public string TransferNumber { get; set; }

        [Required]
        public int SourceWarehouseId { get; set; }

        [ForeignKey("SourceWarehouseId")]
        public virtual Warehouse SourceWarehouse { get; set; }

        [Required]
        public int DestinationWarehouseId { get; set; }

        [ForeignKey("DestinationWarehouseId")]
        public virtual Warehouse DestinationWarehouse { get; set; }

        [Required]
        public int SellerOfferId { get; set; }

        [ForeignKey("SellerOfferId")]
        public virtual SellerOffer SellerOffer { get; set; }

        public int Quantity { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Completed"; // Pending, InTransit, Completed, Cancelled

        public DateTime? CompletedAt { get; set; }

        [StringLength(300)]
        public string Notes { get; set; }
    }
}