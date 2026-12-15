using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class CheckoutViewModel
    {
        public CartPageViewModel Cart { get; set; }
        public List<CustomerAddress> SavedAddresses { get; set; } = new List<CustomerAddress>();
        public int? SelectedAddressId { get; set; }

        [Required, EmailAddress, StringLength(150)]
        [Display(Name = "Email Address")]
        public string CustomerEmail { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Recipient Full Name")]
        public string ShippingRecipientName { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "Mobile Phone")]
        public string ShippingPhone { get; set; }

        [Required, StringLength(300)]
        [Display(Name = "Street Address / House / Flat")]
        public string ShippingAddressLine { get; set; }

        [StringLength(120)]
        [Display(Name = "Area / Block / Sector")]
        public string ShippingArea { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "City")]
        public string ShippingCity { get; set; } = "Karachi";

        [Required, StringLength(100)]
        [Display(Name = "Province")]
        public string ShippingProvince { get; set; } = "Sindh";

        [StringLength(20)]
        [Display(Name = "Postal Code")]
        public string ShippingPostalCode { get; set; }

        [Required]
        public PaymentMethodType PaymentMethod { get; set; } = PaymentMethodType.CashOnDelivery;

        [StringLength(500)]
        [Display(Name = "Delivery Instructions (Optional)")]
        public string CustomerNotes { get; set; }

        public bool SaveAddressToProfile { get; set; } = true;
    }

    public class OrderDetailsViewModel
    {
        public Order Order { get; set; }
        public List<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();
        public bool CanCancel { get; set; }
        public bool CanRequestReturn { get; set; }
    }
}