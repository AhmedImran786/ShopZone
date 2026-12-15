using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }
        public int SellerOfferId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductSlug { get; set; }
        public string ImageUrl { get; set; }
        public int SellerId { get; set; }
        public string SellerName { get; set; }
        public bool IsExpress { get; set; }
        public decimal UnitPricePkr { get; set; }
        public decimal RegularPricePkr { get; set; }
        public int Quantity { get; set; }
        public int MaxAvailableStock { get; set; }
        public decimal LineTotalPkr => UnitPricePkr * Quantity;
    }

    public class CartPageViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();
        public string AppliedCouponCode { get; set; }
        public decimal SubtotalPkr { get; set; }
        public decimal ShippingFeePkr { get; set; }
        public decimal CouponDiscountPkr { get; set; }
        public decimal GrandTotalPkr { get; set; }
        public decimal FreeShippingThresholdPkr { get; set; } = 3000m;
        public decimal AmountRemainingForFreeShippingPkr { get; set; }
    }

    public class CustomerProfileViewModel
    {
        [Required, StringLength(120)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Mobile Number")]
        public string PhoneNumber { get; set; }

        [StringLength(60)]
        [Display(Name = "Preferred City")]
        public string PreferredCity { get; set; }
    }

    public class CustomerAddressFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string Label { get; set; } = "Home";

        [Required, StringLength(120)]
        [Display(Name = "Recipient Name")]
        public string RecipientName { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Recipient Phone")]
        public string RecipientPhone { get; set; }

        [Required, StringLength(250)]
        [Display(Name = "Street Address / House / Flat")]
        public string AddressLine1 { get; set; }

        [StringLength(250)]
        [Display(Name = "Area / Sector / Landmark")]
        public string AddressLine2 { get; set; }

        [Required, StringLength(80)]
        public string City { get; set; } = "Karachi";

        [Required, StringLength(80)]
        public string Province { get; set; } = "Sindh";

        [StringLength(20)]
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; }

        public bool IsDefault { get; set; }
    }
}