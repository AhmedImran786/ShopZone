using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class SellerRegistrationViewModel
    {
        [Required, StringLength(150)]
        [Display(Name = "Store Display Name")]
        public string StoreName { get; set; }

        [Required, StringLength(200)]
        [Display(Name = "Legal Business Name")]
        public string LegalBusinessName { get; set; }

        [StringLength(50)]
        [Display(Name = "NTN / STRN (Optional)")]
        public string TaxRegistrationNumber { get; set; }

        [Required, EmailAddress, StringLength(150)]
        [Display(Name = "Business Email")]
        public string ContactEmail { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "Business Phone")]
        public string ContactPhone { get; set; }

        [Required, StringLength(300)]
        [Display(Name = "Warehouse / Pickup Address")]
        public string BusinessAddress { get; set; }

        [Required, StringLength(100)]
        public string City { get; set; } = "Karachi";

        [Required, StringLength(100)]
        public string Province { get; set; } = "Sindh";

        [StringLength(1000)]
        [Display(Name = "Store Description")]
        public string StoreDescription { get; set; }

        [StringLength(150)]
        [Display(Name = "Bank Name")]
        public string BankName { get; set; }

        [StringLength(150)]
        [Display(Name = "Account Title")]
        public string AccountTitle { get; set; }

        [StringLength(50)]
        [Display(Name = "Account Number")]
        public string AccountNumber { get; set; }

        [StringLength(50)]
        [Display(Name = "IBAN")]
        public string Iban { get; set; }
    }

    public class SellerDashboardViewModel
    {
        public Seller Seller { get; set; }
        public int ActiveOffersCount { get; set; }
        public int PendingShipmentsCount { get; set; }
        public int LowStockItemsCount { get; set; }
        public decimal GrossSalesPkr { get; set; }
        public decimal TotalNetEarningsPkr { get; set; }
        public decimal TotalPaidOutPkr { get; set; }
        public decimal AvailableBalancePkr { get; set; }
        public List<Shipment> RecentShipments { get; set; } = new List<Shipment>();
        public List<ReturnRequest> OpenReturns { get; set; } = new List<ReturnRequest>();
    }

    public class CreateSellerOfferViewModel
    {
        [Required]
        [Display(Name = "Select Catalog Product")]
        public int ProductId { get; set; }

        [Required, StringLength(64)]
        [Display(Name = "Your Seller SKU")]
        public string SellerSku { get; set; }

        [Required, Range(1, 10000000)]
        [Display(Name = "Regular Price (PKR)")]
        public decimal RegularPricePkr { get; set; }

        [Range(1, 10000000)]
        [Display(Name = "Sale Price (PKR, Optional)")]
        public decimal? SalePricePkr { get; set; }

        [Required, Range(0, 100000)]
        [Display(Name = "Initial Stock Quantity")]
        public int InitialStockQuantity { get; set; } = 10;

        public bool IsExpressFulfilled { get; set; }
        public bool FreeShipping { get; set; } = true;

        [StringLength(200)]
        public string WarrantyInfo { get; set; } = "1 Year Brand Warranty";
    }

    public class SellerFinanceViewModel
    {
        public Seller Seller { get; set; }
        public decimal AvailableBalancePkr { get; set; }
        public List<FinancialLedgerEntry> LedgerEntries { get; set; } = new List<FinancialLedgerEntry>();
        public List<SellerPayout> Payouts { get; set; } = new List<SellerPayout>();
        public List<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();
    }
}