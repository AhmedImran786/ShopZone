namespace ShopZone.Web.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FullMarketplaceSchema : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AuditLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        Action = c.String(nullable: false, maxLength: 100),
                        EntityName = c.String(nullable: false, maxLength: 100),
                        EntityId = c.String(maxLength: 64),
                        OldValuesJson = c.String(),
                        NewValuesJson = c.String(),
                        IpAddress = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Banners",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 150),
                        Subtitle = c.String(maxLength: 250),
                        ImageUrl = c.String(nullable: false, maxLength: 255),
                        MobileImageUrl = c.String(maxLength: 255),
                        TargetUrl = c.String(maxLength: 255),
                        PlacementZone = c.String(nullable: false, maxLength: 50),
                        DisplayOrder = c.Int(nullable: false),
                        StartDate = c.DateTime(),
                        EndDate = c.DateTime(),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Brands",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Slug = c.String(nullable: false, maxLength: 140),
                        Description = c.String(maxLength: 500),
                        LogoUrl = c.String(maxLength: 255),
                        IsFeatured = c.Boolean(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        MetaTitle = c.String(maxLength: 160),
                        MetaDescription = c.String(maxLength: 320),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Slug, unique: true, name: "IX_Brand_Slug");
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 250),
                        Slug = c.String(nullable: false, maxLength: 270),
                        MasterSku = c.String(nullable: false, maxLength: 64),
                        Barcode = c.String(maxLength: 64),
                        CategoryId = c.Int(nullable: false),
                        BrandId = c.Int(),
                        ShortDescription = c.String(maxLength: 500),
                        FullDescription = c.String(),
                        SpecificationsJson = c.String(),
                        VideoUrl = c.String(maxLength: 255),
                        Tags = c.String(maxLength: 500),
                        BasePricePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        WeightKg = c.Decimal(precision: 10, scale: 3),
                        Status = c.Int(nullable: false),
                        IsFeatured = c.Boolean(nullable: false),
                        IsTrending = c.Boolean(nullable: false),
                        AverageRating = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ReviewCount = c.Int(nullable: false),
                        TotalSoldCount = c.Int(nullable: false),
                        MetaTitle = c.String(maxLength: 160),
                        MetaDescription = c.String(maxLength: 320),
                        CanonicalUrl = c.String(maxLength: 255),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Brands", t => t.BrandId)
                .ForeignKey("dbo.Categories", t => t.CategoryId)
                .Index(t => t.Slug, unique: true, name: "IX_Product_Slug")
                .Index(t => t.MasterSku, unique: true, name: "IX_Product_MasterSku")
                .Index(t => t.CategoryId)
                .Index(t => t.BrandId);
            
            CreateTable(
                "dbo.ProductAttributeValues",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        ProductAttributeId = c.Int(nullable: false),
                        Value = c.String(nullable: false, maxLength: 200),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.ProductAttributes", t => t.ProductAttributeId)
                .Index(t => t.ProductId)
                .Index(t => t.ProductAttributeId);
            
            CreateTable(
                "dbo.ProductAttributes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Unit = c.String(maxLength: 50),
                        IsFilterable = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Slug = c.String(nullable: false, maxLength: 140),
                        Description = c.String(maxLength: 500),
                        ParentCategoryId = c.Int(),
                        IconClass = c.String(maxLength: 100),
                        ImageUrl = c.String(maxLength: 255),
                        BannerImageUrl = c.String(maxLength: 255),
                        DisplayOrder = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        ShowInMegaMenu = c.Boolean(nullable: false),
                        IsFeatured = c.Boolean(nullable: false),
                        DefaultCommissionRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MetaTitle = c.String(maxLength: 160),
                        MetaDescription = c.String(maxLength: 320),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Categories", t => t.ParentCategoryId)
                .Index(t => t.Slug, unique: true, name: "IX_Category_Slug")
                .Index(t => t.ParentCategoryId);
            
            CreateTable(
                "dbo.ProductImages",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        ProductVariantId = c.Int(),
                        ImageUrl = c.String(nullable: false, maxLength: 255),
                        AltText = c.String(maxLength: 200),
                        IsPrimary = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.ProductVariants", t => t.ProductVariantId)
                .Index(t => t.ProductId)
                .Index(t => t.ProductVariantId);
            
            CreateTable(
                "dbo.ProductVariants",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        VariantSku = c.String(nullable: false, maxLength: 64),
                        Barcode = c.String(maxLength: 64),
                        ColorName = c.String(maxLength: 60),
                        ColorHex = c.String(maxLength: 20),
                        SizeName = c.String(maxLength: 60),
                        VariantTitle = c.String(maxLength: 120),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => t.ProductId)
                .Index(t => t.VariantSku, unique: true, name: "IX_ProductVariant_Sku");
            
            CreateTable(
                "dbo.SellerOffers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        ProductVariantId = c.Int(),
                        SellerId = c.Int(nullable: false),
                        SellerSku = c.String(nullable: false, maxLength: 64),
                        Condition = c.Int(nullable: false),
                        RegularPricePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SalePricePkr = c.Decimal(precision: 18, scale: 2),
                        SaleStartDate = c.DateTime(),
                        SaleEndDate = c.DateTime(),
                        IsExpressFulfilled = c.Boolean(nullable: false),
                        EstimatedDeliveryMinDays = c.Int(nullable: false),
                        EstimatedDeliveryMaxDays = c.Int(nullable: false),
                        ShippingFeePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FreeShipping = c.Boolean(nullable: false),
                        WarrantyInfo = c.String(maxLength: 200),
                        MaxOrderQuantity = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        IsBuyBoxWinner = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.ProductVariants", t => t.ProductVariantId)
                .Index(t => t.ProductId)
                .Index(t => t.ProductVariantId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.InventoryItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SellerOfferId = c.Int(nullable: false),
                        WarehouseId = c.Int(nullable: false),
                        QuantityOnHand = c.Int(nullable: false),
                        ReservedQuantity = c.Int(nullable: false),
                        LowStockThreshold = c.Int(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SellerOffers", t => t.SellerOfferId)
                .ForeignKey("dbo.Warehouses", t => t.WarehouseId)
                .Index(t => t.SellerOfferId)
                .Index(t => t.WarehouseId);
            
            CreateTable(
                "dbo.Warehouses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Code = c.String(nullable: false, maxLength: 30),
                        SellerId = c.Int(),
                        Address = c.String(nullable: false, maxLength: 300),
                        City = c.String(nullable: false, maxLength: 100),
                        Province = c.String(maxLength: 100),
                        ContactPhone = c.String(maxLength: 30),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.Code, unique: true, name: "IX_Warehouse_Code")
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.Sellers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        StoreName = c.String(nullable: false, maxLength: 150),
                        StoreSlug = c.String(nullable: false, maxLength: 160),
                        LegalBusinessName = c.String(nullable: false, maxLength: 200),
                        TaxRegistrationNumber = c.String(maxLength: 50),
                        ContactEmail = c.String(nullable: false, maxLength: 150),
                        ContactPhone = c.String(nullable: false, maxLength: 30),
                        BusinessAddress = c.String(nullable: false, maxLength: 300),
                        City = c.String(nullable: false, maxLength: 100),
                        Province = c.String(maxLength: 100),
                        StoreLogoUrl = c.String(maxLength: 255),
                        StoreBannerUrl = c.String(maxLength: 255),
                        StoreDescription = c.String(maxLength: 1000),
                        BankName = c.String(maxLength: 150),
                        AccountTitle = c.String(maxLength: 150),
                        AccountNumber = c.String(maxLength: 50),
                        Iban = c.String(maxLength: 50),
                        IsPlatformOwned = c.Boolean(nullable: false),
                        ApprovalStatus = c.Int(nullable: false),
                        RejectionReason = c.String(maxLength: 500),
                        ApprovedAt = c.DateTime(),
                        CustomCommissionRate = c.Decimal(precision: 18, scale: 2),
                        RatingAverage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalReviews = c.Int(nullable: false),
                        IsFeatured = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.StoreSlug, unique: true, name: "IX_Seller_StoreSlug");
            
            CreateTable(
                "dbo.SellerDocuments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SellerId = c.Int(nullable: false),
                        DocumentType = c.String(nullable: false, maxLength: 100),
                        FileUrl = c.String(nullable: false, maxLength: 255),
                        OriginalFileName = c.String(maxLength: 200),
                        IsVerified = c.Boolean(nullable: false),
                        VerificationNotes = c.String(maxLength: 300),
                        VerifiedAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.CartItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ShoppingCartId = c.Int(nullable: false),
                        SellerOfferId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        UnitPriceSnapshotPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SellerOffers", t => t.SellerOfferId)
                .ForeignKey("dbo.ShoppingCarts", t => t.ShoppingCartId)
                .Index(t => t.ShoppingCartId)
                .Index(t => t.SellerOfferId);
            
            CreateTable(
                "dbo.ShoppingCarts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        GuestToken = c.String(maxLength: 100),
                        AppliedCouponCode = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.CommissionRules",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        CategoryId = c.Int(),
                        SellerId = c.Int(),
                        CommissionRatePercent = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FixedFeePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Categories", t => t.CategoryId)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.CategoryId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.Coupons",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 50),
                        Title = c.String(nullable: false, maxLength: 150),
                        DiscountType = c.Int(nullable: false),
                        DiscountValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MinimumOrderAmountPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MaxDiscountAmountPkr = c.Decimal(precision: 18, scale: 2),
                        CategoryId = c.Int(),
                        BrandId = c.Int(),
                        SellerId = c.Int(),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        TotalUsageLimit = c.Int(),
                        PerCustomerLimit = c.Int(nullable: false),
                        TimesUsed = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Brands", t => t.BrandId)
                .ForeignKey("dbo.Categories", t => t.CategoryId)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.Code, unique: true, name: "IX_Coupon_Code")
                .Index(t => t.CategoryId)
                .Index(t => t.BrandId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.CustomerAddresses",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        Label = c.String(nullable: false, maxLength: 50),
                        RecipientName = c.String(nullable: false, maxLength: 100),
                        PhoneNumber = c.String(nullable: false, maxLength: 30),
                        StreetAddress = c.String(nullable: false, maxLength: 300),
                        AreaOrSector = c.String(maxLength: 120),
                        City = c.String(nullable: false, maxLength: 100),
                        Province = c.String(maxLength: 100),
                        PostalCode = c.String(maxLength: 20),
                        IsDefaultShipping = c.Boolean(nullable: false),
                        IsDefaultBilling = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.FinancialLedgerEntries",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EntryType = c.String(nullable: false, maxLength: 50),
                        SellerId = c.Int(),
                        OrderId = c.Int(),
                        SellerPayoutId = c.Int(),
                        CreditPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DebitPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RunningBalancePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Description = c.String(nullable: false, maxLength: 300),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .ForeignKey("dbo.SellerPayouts", t => t.SellerPayoutId)
                .Index(t => t.SellerId)
                .Index(t => t.OrderId)
                .Index(t => t.SellerPayoutId);
            
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderNumber = c.String(nullable: false, maxLength: 40),
                        CustomerUserId = c.String(maxLength: 128),
                        CustomerEmail = c.String(nullable: false, maxLength: 150),
                        ShippingRecipientName = c.String(nullable: false, maxLength: 100),
                        ShippingPhone = c.String(nullable: false, maxLength: 30),
                        ShippingAddressLine = c.String(nullable: false, maxLength: 300),
                        ShippingArea = c.String(maxLength: 120),
                        ShippingCity = c.String(nullable: false, maxLength: 100),
                        ShippingProvince = c.String(maxLength: 100),
                        ShippingPostalCode = c.String(maxLength: 20),
                        SubtotalPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ShippingTotalPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountTotalPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxTotalPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        GrandTotalPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CouponCode = c.String(maxLength: 50),
                        PaymentMethod = c.Int(nullable: false),
                        PaymentStatus = c.Int(nullable: false),
                        OrderStatus = c.Int(nullable: false),
                        CustomerNotes = c.String(maxLength: 500),
                        CancellationReason = c.String(maxLength: 500),
                        CancelledAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.CustomerUserId)
                .Index(t => t.OrderNumber, unique: true, name: "IX_Order_OrderNumber")
                .Index(t => t.CustomerUserId);
            
            CreateTable(
                "dbo.OrderItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        SellerId = c.Int(nullable: false),
                        SellerOfferId = c.Int(nullable: false),
                        ShipmentId = c.Int(),
                        ProductNameSnapshot = c.String(nullable: false, maxLength: 250),
                        VariantTitleSnapshot = c.String(maxLength: 120),
                        SkuSnapshot = c.String(nullable: false, maxLength: 64),
                        Quantity = c.Int(nullable: false),
                        UnitPricePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountAmountPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LineTotalPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CommissionRatePercent = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PlatformCommissionPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SellerNetEarningsPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ItemStatus = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .ForeignKey("dbo.SellerOffers", t => t.SellerOfferId)
                .ForeignKey("dbo.Shipments", t => t.ShipmentId)
                .Index(t => t.OrderId)
                .Index(t => t.SellerId)
                .Index(t => t.SellerOfferId)
                .Index(t => t.ShipmentId);
            
            CreateTable(
                "dbo.Shipments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ShipmentNumber = c.String(nullable: false, maxLength: 40),
                        OrderId = c.Int(nullable: false),
                        SellerId = c.Int(nullable: false),
                        CourierName = c.String(maxLength: 100),
                        TrackingNumber = c.String(maxLength: 100),
                        Status = c.Int(nullable: false),
                        ShippedAt = c.DateTime(),
                        DeliveredAt = c.DateTime(),
                        DeliveryNotes = c.String(maxLength: 300),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.ShipmentNumber, unique: true, name: "IX_Shipment_ShipmentNumber")
                .Index(t => t.OrderId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.PaymentTransactions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        TransactionReference = c.String(nullable: false, maxLength: 100),
                        PaymentMethod = c.Int(nullable: false),
                        GatewayName = c.String(maxLength: 80),
                        AmountPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.Int(nullable: false),
                        GatewayRawResponse = c.String(),
                        PaidAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.SellerPayouts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PayoutReference = c.String(nullable: false, maxLength: 40),
                        SellerId = c.Int(nullable: false),
                        AmountPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.Int(nullable: false),
                        BankNameSnapshot = c.String(maxLength: 150),
                        AccountNumberSnapshot = c.String(maxLength: 50),
                        BankTransferReference = c.String(maxLength: 100),
                        AdminNotes = c.String(maxLength: 500),
                        ProcessedAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.FlashSaleCampaigns",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 150),
                        Description = c.String(maxLength: 500),
                        BannerUrl = c.String(maxLength: 255),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.GiftCards",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 40),
                        InitialBalancePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RemainingBalancePkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AssignedToUserId = c.String(maxLength: 128),
                        ExpiresAt = c.DateTime(),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.AssignedToUserId)
                .Index(t => t.Code, unique: true, name: "IX_GiftCard_Code")
                .Index(t => t.AssignedToUserId);
            
            CreateTable(
                "dbo.HomepageSections",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 120),
                        SectionKey = c.String(nullable: false, maxLength: 60),
                        DisplayOrder = c.Int(nullable: false),
                        MaxItemsToShow = c.Int(nullable: false),
                        IsVisible = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.InventoryTransactions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        InventoryItemId = c.Int(nullable: false),
                        MovementType = c.Int(nullable: false),
                        QuantityChange = c.Int(nullable: false),
                        BalanceAfter = c.Int(nullable: false),
                        ReferenceNumber = c.String(maxLength: 100),
                        Notes = c.String(maxLength: 300),
                        PerformedByUserId = c.String(maxLength: 128),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.InventoryItems", t => t.InventoryItemId)
                .Index(t => t.InventoryItemId);
            
            CreateTable(
                "dbo.ProductQuestions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        AskedByUserId = c.String(nullable: false, maxLength: 128),
                        QuestionText = c.String(nullable: false, maxLength: 1000),
                        AnswerText = c.String(maxLength: 1500),
                        AnsweredByUserId = c.String(maxLength: 128),
                        AnsweredAt = c.DateTime(),
                        IsPublished = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.AskedByUserId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => t.ProductId)
                .Index(t => t.AskedByUserId);
            
            CreateTable(
                "dbo.ProductReviews",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        UserId = c.String(nullable: false, maxLength: 128),
                        OrderItemId = c.Int(),
                        Rating = c.Int(nullable: false),
                        Title = c.String(maxLength: 150),
                        Comment = c.String(nullable: false, maxLength: 2000),
                        IsVerifiedPurchase = c.Boolean(nullable: false),
                        IsApproved = c.Boolean(nullable: false),
                        SellerReply = c.String(maxLength: 1000),
                        SellerRepliedAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.ProductId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.ProductViewLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        GuestToken = c.String(maxLength: 100),
                        ProductId = c.Int(nullable: false),
                        ViewedAt = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.ReturnRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ReturnNumber = c.String(nullable: false, maxLength: 40),
                        OrderId = c.Int(nullable: false),
                        OrderItemId = c.Int(nullable: false),
                        SellerId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Reason = c.String(nullable: false, maxLength: 150),
                        Comments = c.String(maxLength: 1000),
                        EvidenceImageUrl = c.String(maxLength: 255),
                        Status = c.String(nullable: false, maxLength: 40),
                        AdminOrSellerNotes = c.String(maxLength: 500),
                        RefundAmountPkr = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ResolvedAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.OrderItems", t => t.OrderItemId)
                .ForeignKey("dbo.Sellers", t => t.SellerId)
                .Index(t => t.OrderId)
                .Index(t => t.OrderItemId)
                .Index(t => t.SellerId);
            
            CreateTable(
                "dbo.RewardPointTransactions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        PointsChange = c.Int(nullable: false),
                        BalanceAfter = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 200),
                        OrderId = c.Int(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.SearchLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        SearchTerm = c.String(nullable: false, maxLength: 200),
                        ResultCount = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.SiteSettings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SettingKey = c.String(nullable: false, maxLength: 100),
                        SettingValue = c.String(nullable: false),
                        Description = c.String(maxLength: 250),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.SettingKey, unique: true, name: "IX_SiteSetting_Key");
            
            CreateTable(
                "dbo.StockTransfers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TransferNumber = c.String(nullable: false, maxLength: 40),
                        SourceWarehouseId = c.Int(nullable: false),
                        DestinationWarehouseId = c.Int(nullable: false),
                        SellerOfferId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Status = c.String(nullable: false, maxLength: 30),
                        CompletedAt = c.DateTime(),
                        Notes = c.String(maxLength: 300),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Warehouses", t => t.DestinationWarehouseId)
                .ForeignKey("dbo.SellerOffers", t => t.SellerOfferId)
                .ForeignKey("dbo.Warehouses", t => t.SourceWarehouseId)
                .Index(t => t.SourceWarehouseId)
                .Index(t => t.DestinationWarehouseId)
                .Index(t => t.SellerOfferId);
            
            CreateTable(
                "dbo.SupportTickets",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TicketNumber = c.String(nullable: false, maxLength: 40),
                        UserId = c.String(nullable: false, maxLength: 128),
                        OrderId = c.Int(),
                        Category = c.String(nullable: false, maxLength: 80),
                        Priority = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        Subject = c.String(nullable: false, maxLength: 200),
                        AssignedToStaffId = c.String(maxLength: 128),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.TicketMessages",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SupportTicketId = c.Int(nullable: false),
                        SenderUserId = c.String(nullable: false, maxLength: 128),
                        IsStaffReply = c.Boolean(nullable: false),
                        MessageBody = c.String(nullable: false),
                        AttachmentUrl = c.String(maxLength: 255),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.SenderUserId)
                .ForeignKey("dbo.SupportTickets", t => t.SupportTicketId)
                .Index(t => t.SupportTicketId)
                .Index(t => t.SenderUserId);
            
            CreateTable(
                "dbo.UserNotifications",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        Title = c.String(nullable: false, maxLength: 150),
                        Message = c.String(nullable: false, maxLength: 500),
                        ActionUrl = c.String(maxLength: 255),
                        IsRead = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.WishlistItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ProductId = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.ProductId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WishlistItems", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.WishlistItems", "ProductId", "dbo.Products");
            DropForeignKey("dbo.UserNotifications", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.SupportTickets", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.SupportTickets", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.TicketMessages", "SupportTicketId", "dbo.SupportTickets");
            DropForeignKey("dbo.TicketMessages", "SenderUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.StockTransfers", "SourceWarehouseId", "dbo.Warehouses");
            DropForeignKey("dbo.StockTransfers", "SellerOfferId", "dbo.SellerOffers");
            DropForeignKey("dbo.StockTransfers", "DestinationWarehouseId", "dbo.Warehouses");
            DropForeignKey("dbo.RewardPointTransactions", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ReturnRequests", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.ReturnRequests", "OrderItemId", "dbo.OrderItems");
            DropForeignKey("dbo.ReturnRequests", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.ProductViewLogs", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ProductReviews", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ProductReviews", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ProductQuestions", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ProductQuestions", "AskedByUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.InventoryTransactions", "InventoryItemId", "dbo.InventoryItems");
            DropForeignKey("dbo.GiftCards", "AssignedToUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.FinancialLedgerEntries", "SellerPayoutId", "dbo.SellerPayouts");
            DropForeignKey("dbo.SellerPayouts", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.FinancialLedgerEntries", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.FinancialLedgerEntries", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.PaymentTransactions", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.Shipments", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.Shipments", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.OrderItems", "ShipmentId", "dbo.Shipments");
            DropForeignKey("dbo.OrderItems", "SellerOfferId", "dbo.SellerOffers");
            DropForeignKey("dbo.OrderItems", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.OrderItems", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.Orders", "CustomerUserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.CustomerAddresses", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Coupons", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.Coupons", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.Coupons", "BrandId", "dbo.Brands");
            DropForeignKey("dbo.CommissionRules", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.CommissionRules", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.ShoppingCarts", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.CartItems", "ShoppingCartId", "dbo.ShoppingCarts");
            DropForeignKey("dbo.CartItems", "SellerOfferId", "dbo.SellerOffers");
            DropForeignKey("dbo.ProductImages", "ProductVariantId", "dbo.ProductVariants");
            DropForeignKey("dbo.SellerOffers", "ProductVariantId", "dbo.ProductVariants");
            DropForeignKey("dbo.SellerOffers", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Warehouses", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.Sellers", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.SellerOffers", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.SellerDocuments", "SellerId", "dbo.Sellers");
            DropForeignKey("dbo.InventoryItems", "WarehouseId", "dbo.Warehouses");
            DropForeignKey("dbo.InventoryItems", "SellerOfferId", "dbo.SellerOffers");
            DropForeignKey("dbo.ProductVariants", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ProductImages", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Products", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.Categories", "ParentCategoryId", "dbo.Categories");
            DropForeignKey("dbo.Products", "BrandId", "dbo.Brands");
            DropForeignKey("dbo.ProductAttributeValues", "ProductAttributeId", "dbo.ProductAttributes");
            DropForeignKey("dbo.ProductAttributeValues", "ProductId", "dbo.Products");
            DropIndex("dbo.WishlistItems", new[] { "ProductId" });
            DropIndex("dbo.WishlistItems", new[] { "UserId" });
            DropIndex("dbo.UserNotifications", new[] { "UserId" });
            DropIndex("dbo.TicketMessages", new[] { "SenderUserId" });
            DropIndex("dbo.TicketMessages", new[] { "SupportTicketId" });
            DropIndex("dbo.SupportTickets", new[] { "OrderId" });
            DropIndex("dbo.SupportTickets", new[] { "UserId" });
            DropIndex("dbo.StockTransfers", new[] { "SellerOfferId" });
            DropIndex("dbo.StockTransfers", new[] { "DestinationWarehouseId" });
            DropIndex("dbo.StockTransfers", new[] { "SourceWarehouseId" });
            DropIndex("dbo.SiteSettings", "IX_SiteSetting_Key");
            DropIndex("dbo.RewardPointTransactions", new[] { "UserId" });
            DropIndex("dbo.ReturnRequests", new[] { "SellerId" });
            DropIndex("dbo.ReturnRequests", new[] { "OrderItemId" });
            DropIndex("dbo.ReturnRequests", new[] { "OrderId" });
            DropIndex("dbo.ProductViewLogs", new[] { "ProductId" });
            DropIndex("dbo.ProductReviews", new[] { "UserId" });
            DropIndex("dbo.ProductReviews", new[] { "ProductId" });
            DropIndex("dbo.ProductQuestions", new[] { "AskedByUserId" });
            DropIndex("dbo.ProductQuestions", new[] { "ProductId" });
            DropIndex("dbo.InventoryTransactions", new[] { "InventoryItemId" });
            DropIndex("dbo.GiftCards", new[] { "AssignedToUserId" });
            DropIndex("dbo.GiftCards", "IX_GiftCard_Code");
            DropIndex("dbo.SellerPayouts", new[] { "SellerId" });
            DropIndex("dbo.PaymentTransactions", new[] { "OrderId" });
            DropIndex("dbo.Shipments", new[] { "SellerId" });
            DropIndex("dbo.Shipments", new[] { "OrderId" });
            DropIndex("dbo.Shipments", "IX_Shipment_ShipmentNumber");
            DropIndex("dbo.OrderItems", new[] { "ShipmentId" });
            DropIndex("dbo.OrderItems", new[] { "SellerOfferId" });
            DropIndex("dbo.OrderItems", new[] { "SellerId" });
            DropIndex("dbo.OrderItems", new[] { "OrderId" });
            DropIndex("dbo.Orders", new[] { "CustomerUserId" });
            DropIndex("dbo.Orders", "IX_Order_OrderNumber");
            DropIndex("dbo.FinancialLedgerEntries", new[] { "SellerPayoutId" });
            DropIndex("dbo.FinancialLedgerEntries", new[] { "OrderId" });
            DropIndex("dbo.FinancialLedgerEntries", new[] { "SellerId" });
            DropIndex("dbo.CustomerAddresses", new[] { "UserId" });
            DropIndex("dbo.Coupons", new[] { "SellerId" });
            DropIndex("dbo.Coupons", new[] { "BrandId" });
            DropIndex("dbo.Coupons", new[] { "CategoryId" });
            DropIndex("dbo.Coupons", "IX_Coupon_Code");
            DropIndex("dbo.CommissionRules", new[] { "SellerId" });
            DropIndex("dbo.CommissionRules", new[] { "CategoryId" });
            DropIndex("dbo.ShoppingCarts", new[] { "UserId" });
            DropIndex("dbo.CartItems", new[] { "SellerOfferId" });
            DropIndex("dbo.CartItems", new[] { "ShoppingCartId" });
            DropIndex("dbo.SellerDocuments", new[] { "SellerId" });
            DropIndex("dbo.Sellers", "IX_Seller_StoreSlug");
            DropIndex("dbo.Sellers", new[] { "UserId" });
            DropIndex("dbo.Warehouses", new[] { "SellerId" });
            DropIndex("dbo.Warehouses", "IX_Warehouse_Code");
            DropIndex("dbo.InventoryItems", new[] { "WarehouseId" });
            DropIndex("dbo.InventoryItems", new[] { "SellerOfferId" });
            DropIndex("dbo.SellerOffers", new[] { "SellerId" });
            DropIndex("dbo.SellerOffers", new[] { "ProductVariantId" });
            DropIndex("dbo.SellerOffers", new[] { "ProductId" });
            DropIndex("dbo.ProductVariants", "IX_ProductVariant_Sku");
            DropIndex("dbo.ProductVariants", new[] { "ProductId" });
            DropIndex("dbo.ProductImages", new[] { "ProductVariantId" });
            DropIndex("dbo.ProductImages", new[] { "ProductId" });
            DropIndex("dbo.Categories", new[] { "ParentCategoryId" });
            DropIndex("dbo.Categories", "IX_Category_Slug");
            DropIndex("dbo.ProductAttributeValues", new[] { "ProductAttributeId" });
            DropIndex("dbo.ProductAttributeValues", new[] { "ProductId" });
            DropIndex("dbo.Products", new[] { "BrandId" });
            DropIndex("dbo.Products", new[] { "CategoryId" });
            DropIndex("dbo.Products", "IX_Product_MasterSku");
            DropIndex("dbo.Products", "IX_Product_Slug");
            DropIndex("dbo.Brands", "IX_Brand_Slug");
            DropTable("dbo.WishlistItems");
            DropTable("dbo.UserNotifications");
            DropTable("dbo.TicketMessages");
            DropTable("dbo.SupportTickets");
            DropTable("dbo.StockTransfers");
            DropTable("dbo.SiteSettings");
            DropTable("dbo.SearchLogs");
            DropTable("dbo.RewardPointTransactions");
            DropTable("dbo.ReturnRequests");
            DropTable("dbo.ProductViewLogs");
            DropTable("dbo.ProductReviews");
            DropTable("dbo.ProductQuestions");
            DropTable("dbo.InventoryTransactions");
            DropTable("dbo.HomepageSections");
            DropTable("dbo.GiftCards");
            DropTable("dbo.FlashSaleCampaigns");
            DropTable("dbo.SellerPayouts");
            DropTable("dbo.PaymentTransactions");
            DropTable("dbo.Shipments");
            DropTable("dbo.OrderItems");
            DropTable("dbo.Orders");
            DropTable("dbo.FinancialLedgerEntries");
            DropTable("dbo.CustomerAddresses");
            DropTable("dbo.Coupons");
            DropTable("dbo.CommissionRules");
            DropTable("dbo.ShoppingCarts");
            DropTable("dbo.CartItems");
            DropTable("dbo.SellerDocuments");
            DropTable("dbo.Sellers");
            DropTable("dbo.Warehouses");
            DropTable("dbo.InventoryItems");
            DropTable("dbo.SellerOffers");
            DropTable("dbo.ProductVariants");
            DropTable("dbo.ProductImages");
            DropTable("dbo.Categories");
            DropTable("dbo.ProductAttributes");
            DropTable("dbo.ProductAttributeValues");
            DropTable("dbo.Products");
            DropTable("dbo.Brands");
            DropTable("dbo.Banners");
            DropTable("dbo.AuditLogs");
        }
    }
}
