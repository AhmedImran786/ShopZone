using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopZone.Web.Models.Entities
{
    public class CustomerAddress : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [Required]
        [StringLength(50)]
        public string Label { get; set; } // Home, Office, Other

        [Required]
        [StringLength(100)]
        public string RecipientName { get; set; }

        [Required]
        [StringLength(30)]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(300)]
        public string StreetAddress { get; set; }

        [StringLength(120)]
        public string AreaOrSector { get; set; } // e.g., Gulshan-e-Iqbal, DHA Phase 6

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string Province { get; set; }

        [StringLength(20)]
        public string PostalCode { get; set; }

        public bool IsDefaultShipping { get; set; } = false;

        public bool IsDefaultBilling { get; set; } = false;
    }

    public class ShoppingCart : BaseEntity
    {
        // Null for guest carts (tracked via GuestToken cookie), populated when logged in
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [StringLength(100)]
        public string GuestToken { get; set; }

        [StringLength(50)]
        public string AppliedCouponCode { get; set; }

        public virtual ICollection<CartItem> Items { get; set; } = new HashSet<CartItem>();
    }

    public class CartItem : BaseEntity
    {
        [Required]
        public int ShoppingCartId { get; set; }

        [ForeignKey("ShoppingCartId")]
        public virtual ShoppingCart ShoppingCart { get; set; }

        [Required]
        public int SellerOfferId { get; set; }

        [ForeignKey("SellerOfferId")]
        public virtual SellerOffer SellerOffer { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal UnitPriceSnapshotPkr { get; set; }
    }

    public class WishlistItem : BaseEntity
    {
        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }

    public class ProductViewLog : BaseEntity
    {
        [StringLength(128)]
        public string UserId { get; set; }

        [StringLength(100)]
        public string GuestToken { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
    }

    public class SearchLog : BaseEntity
    {
        [StringLength(128)]
        public string UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string SearchTerm { get; set; }

        public int ResultCount { get; set; }
    }
}