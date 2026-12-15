using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity.EntityFramework;
using ShopZone.Web.Models;
using ShopZone.Web.Models.Entities;

namespace ShopZone.Web.Data
{
    public class ShopZoneDbContext : IdentityDbContext<ApplicationUser>
    {
        public ShopZoneDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
            this.Configuration.LazyLoadingEnabled = true;
            this.Configuration.ProxyCreationEnabled = true;
        }

        public static ShopZoneDbContext Create()
        {
            return new ShopZoneDbContext();
        }

        // Sellers
        public DbSet<Seller> Sellers { get; set; }
        public DbSet<SellerDocument> SellerDocuments { get; set; }

        // Catalogue
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<ProductAttributeValue> ProductAttributeValues { get; set; }

        // Hybrid Marketplace Offers & Inventory
        public DbSet<SellerOffer> SellerOffers { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }

        // Customers & Shopping
        public DbSet<CustomerAddress> CustomerAddresses { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<ProductViewLog> ProductViewLogs { get; set; }
        public DbSet<SearchLog> SearchLogs { get; set; }

        // Orders & Fulfilment
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ReturnRequest> ReturnRequests { get; set; }

        // Finance & Commissions
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<CommissionRule> CommissionRules { get; set; }
        public DbSet<SellerPayout> SellerPayouts { get; set; }
        public DbSet<FinancialLedgerEntry> FinancialLedgerEntries { get; set; }

        // Marketing & Loyalty
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<FlashSaleCampaign> FlashSaleCampaigns { get; set; }
        public DbSet<GiftCard> GiftCards { get; set; }
        public DbSet<RewardPointTransaction> RewardPointTransactions { get; set; }

        // Reviews, Support, Notifications, CMS & Audit
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<ProductQuestion> ProductQuestions { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<TicketMessage> TicketMessages { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<HomepageSection> HomepageSections { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            // Enforce decimal(18, 2) globally for PKR amounts
            modelBuilder.Properties<decimal>()
                .Configure(c => c.HasPrecision(18, 2));

            // Product weight needs 3 decimal places
            modelBuilder.Entity<Product>()
                .Property(p => p.WeightKg)
                .HasPrecision(10, 3);

            // Unique Indexes for Slugs, SKUs & Business Keys
            AddUniqueIndex(modelBuilder.Entity<Seller>().Property(x => x.StoreSlug), "IX_Seller_StoreSlug");
            AddUniqueIndex(modelBuilder.Entity<Category>().Property(x => x.Slug), "IX_Category_Slug");
            AddUniqueIndex(modelBuilder.Entity<Brand>().Property(x => x.Slug), "IX_Brand_Slug");
            AddUniqueIndex(modelBuilder.Entity<Product>().Property(x => x.Slug), "IX_Product_Slug");
            AddUniqueIndex(modelBuilder.Entity<Product>().Property(x => x.MasterSku), "IX_Product_MasterSku");
            AddUniqueIndex(modelBuilder.Entity<ProductVariant>().Property(x => x.VariantSku), "IX_ProductVariant_Sku");
            AddUniqueIndex(modelBuilder.Entity<Warehouse>().Property(x => x.Code), "IX_Warehouse_Code");
            AddUniqueIndex(modelBuilder.Entity<Order>().Property(x => x.OrderNumber), "IX_Order_OrderNumber");
            AddUniqueIndex(modelBuilder.Entity<Shipment>().Property(x => x.ShipmentNumber), "IX_Shipment_ShipmentNumber");
            AddUniqueIndex(modelBuilder.Entity<Coupon>().Property(x => x.Code), "IX_Coupon_Code");
            AddUniqueIndex(modelBuilder.Entity<GiftCard>().Property(x => x.Code), "IX_GiftCard_Code");
            AddUniqueIndex(modelBuilder.Entity<SiteSetting>().Property(x => x.SettingKey), "IX_SiteSetting_Key");
        }

        private static void AddUniqueIndex(
            System.Data.Entity.ModelConfiguration.Configuration.StringPropertyConfiguration property,
            string indexName)
        {
            property.HasColumnAnnotation(
                IndexAnnotation.AnnotationName,
                new IndexAnnotation(new IndexAttribute(indexName) { IsUnique = true }));
        }

        public override int SaveChanges()
        {
            ApplyAuditTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            ApplyAuditTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditTimestamps()
        {
            var entries = ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            var utcNow = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = utcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = utcNow;
                    entry.Property(x => x.CreatedAt).IsModified = false;
                }
            }
        }
    }
}