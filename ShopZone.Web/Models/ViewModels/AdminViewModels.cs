using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public decimal TotalGmvPkr { get; set; }
        public decimal TotalCommissionEarnedPkr { get; set; }
        public int TotalOrdersCount { get; set; }
        public int ActiveSellersCount { get; set; }
        public int PendingSellersCount { get; set; }
        public int PendingPayoutsCount { get; set; }
        public int TotalProductsCount { get; set; }
        public int TotalCustomersCount { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<Seller> PendingSellers { get; set; } = new List<Seller>();
    }

    public class AdminFinanceViewModel
    {
        public List<SellerPayout> Payouts { get; set; } = new List<SellerPayout>();
        public List<CommissionRule> CommissionRules { get; set; } = new List<CommissionRule>();
        public List<FinancialLedgerEntry> RecentLedgerEntries { get; set; } = new List<FinancialLedgerEntry>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Seller> Sellers { get; set; } = new List<Seller>();
    }

    public class CreateCouponViewModel
    {
        [Required, StringLength(50)]
        public string Code { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [Required]
        public DiscountType DiscountType { get; set; } = DiscountType.FixedAmount;

        [Required, Range(1, 1000000)]
        public decimal DiscountValue { get; set; }

        public decimal MinimumOrderAmountPkr { get; set; } = 0m;
        public decimal? MaxDiscountAmountPkr { get; set; }

        [Required]
        public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

        [Required]
        public DateTime EndDate { get; set; } = DateTime.UtcNow.Date.AddMonths(1);

        public int? TotalUsageLimit { get; set; } = 500;
    }
}