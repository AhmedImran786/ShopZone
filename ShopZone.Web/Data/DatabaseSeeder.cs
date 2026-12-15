using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using ShopZone.Web.Models;
using ShopZone.Web.Models.Entities;
using ShopZone.Web.Security;

namespace ShopZone.Web.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(ShopZoneDbContext context)
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            // 1. Seed Roles
            string[] roles =
            {
                AppRoles.SuperAdmin,
                AppRoles.Admin,
                AppRoles.Seller,
                AppRoles.Customer,
                AppRoles.SupportAgent
            };

            foreach (var roleName in roles)
            {
                if (!roleManager.RoleExists(roleName))
                {
                    roleManager.Create(new IdentityRole(roleName));
                }
            }

            // 2. Seed SuperAdmin User
            var adminEmail = "admin@shopzone.pk";
            var adminUser = userManager.FindByEmail(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "ShopZone Super Admin",
                    PhoneNumber = "03000000001",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = userManager.Create(adminUser, "Admin@12345");
                if (result.Succeeded)
                {
                    userManager.AddToRole(adminUser.Id, AppRoles.SuperAdmin);
                }
            }

            // 3. Seed ShopZone Official Retail Seller (First-Party Hybrid Store)
            var retailEmail = "retail@shopzone.pk";
            var retailUser = userManager.FindByEmail(retailEmail);
            if (retailUser == null)
            {
                retailUser = new ApplicationUser
                {
                    UserName = retailEmail,
                    Email = retailEmail,
                    EmailConfirmed = true,
                    FullName = "ShopZone Official Retail",
                    PhoneNumber = "021111746796",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = userManager.Create(retailUser, "Retail@12345");
                if (result.Succeeded)
                {
                    userManager.AddToRole(retailUser.Id, AppRoles.Seller);
                }
            }

            if (retailUser != null && !context.Sellers.Any(s => s.IsPlatformOwned))
            {
                context.Sellers.Add(new Seller
                {
                    UserId = retailUser.Id,
                    StoreName = "ShopZone Express",
                    StoreSlug = "shopzone-express",
                    LegalBusinessName = "ShopZone Pakistan (Pvt.) Ltd.",
                    TaxRegistrationNumber = "NTN-9001001-7",
                    ContactEmail = retailEmail,
                    ContactPhone = "021111746796",
                    BusinessAddress = "Plot 14-C, Shahrah-e-Faisal, PECHS Block 6",
                    City = "Karachi",
                    Province = "Sindh",
                    StoreDescription = "Official first-party retail store fulfilled directly by ShopZone Express warehouses.",
                    IsPlatformOwned = true,
                    ApprovalStatus = SellerApprovalStatus.Approved,
                    ApprovedAt = DateTime.UtcNow,
                    CustomCommissionRate = 0m,
                    RatingAverage = 4.9m,
                    TotalReviews = 1250,
                    IsFeatured = true
                });
                context.SaveChanges();
            }

            // 4. Seed Default ShopZone Fulfilment Warehouses
            if (!context.Warehouses.Any())
            {
                context.Warehouses.AddRange(new List<Warehouse>
                {
                    new Warehouse
                    {
                        Name = "Karachi Central Fulfilment Hub",
                        Code = "KHI-HUB-01",
                        SellerId = null,
                        Address = "Main National Highway, Port Qasim Industrial Zone",
                        City = "Karachi",
                        Province = "Sindh",
                        ContactPhone = "02134567890",
                        IsActive = true
                    },
                    new Warehouse
                    {
                        Name = "Lahore North Fulfilment Hub",
                        Code = "LHR-HUB-01",
                        SellerId = null,
                        Address = "Sundar Industrial Estate, Raiwind Road",
                        City = "Lahore",
                        Province = "Punjab",
                        ContactPhone = "04234567890",
                        IsActive = true
                    }
                });
                context.SaveChanges();
            }

            // 5. Seed Core Categories
            if (!context.Categories.Any())
            {
                var electronics = new Category
                {
                    Name = "Electronics & Mobiles",
                    Slug = "electronics-mobiles",
                    IconClass = "bi bi-phone",
                    DisplayOrder = 1,
                    IsActive = true,
                    ShowInMegaMenu = true,
                    IsFeatured = true,
                    DefaultCommissionRate = 8.00m,
                    MetaTitle = "Buy Mobiles & Electronics Online in Pakistan | ShopZone"
                };

                var fashion = new Category
                {
                    Name = "Fashion & Apparel",
                    Slug = "fashion-apparel",
                    IconClass = "bi bi-bag",
                    DisplayOrder = 2,
                    IsActive = true,
                    ShowInMegaMenu = true,
                    IsFeatured = true,
                    DefaultCommissionRate = 15.00m,
                    MetaTitle = "Men & Women Fashion Online | ShopZone Pakistan"
                };

                var homeLiving = new Category
                {
                    Name = "Home & Kitchen",
                    Slug = "home-kitchen",
                    IconClass = "bi bi-house-heart",
                    DisplayOrder = 3,
                    IsActive = true,
                    ShowInMegaMenu = true,
                    IsFeatured = true,
                    DefaultCommissionRate = 12.00m,
                    MetaTitle = "Home & Kitchen Appliances | ShopZone Pakistan"
                };

                var beauty = new Category
                {
                    Name = "Beauty & Health",
                    Slug = "beauty-health",
                    IconClass = "bi bi-stars",
                    DisplayOrder = 4,
                    IsActive = true,
                    ShowInMegaMenu = true,
                    IsFeatured = true,
                    DefaultCommissionRate = 14.00m,
                    MetaTitle = "Skincare, Perfumes & Health | ShopZone Pakistan"
                };

                context.Categories.AddRange(new[] { electronics, fashion, homeLiving, beauty });
                context.SaveChanges();

                context.Categories.AddRange(new[]
                {
                    new Category { Name = "Smartphones", Slug = "smartphones", ParentCategoryId = electronics.Id, DisplayOrder = 1, IsFeatured = true, DefaultCommissionRate = 7.00m },
                    new Category { Name = "Laptops & Tablets", Slug = "laptops-tablets", ParentCategoryId = electronics.Id, DisplayOrder = 2, IsFeatured = true, DefaultCommissionRate = 7.50m },
                    new Category { Name = "Smartwatches & Audio", Slug = "smartwatches-audio", ParentCategoryId = electronics.Id, DisplayOrder = 3, IsFeatured = true, DefaultCommissionRate = 10.00m },
                    new Category { Name = "Men's Clothing", Slug = "mens-clothing", ParentCategoryId = fashion.Id, DisplayOrder = 1, IsFeatured = true, DefaultCommissionRate = 15.00m },
                    new Category { Name = "Women's Clothing", Slug = "womens-clothing", ParentCategoryId = fashion.Id, DisplayOrder = 2, IsFeatured = true, DefaultCommissionRate = 15.00m },
                    new Category { Name = "Kitchen Appliances", Slug = "kitchen-appliances", ParentCategoryId = homeLiving.Id, DisplayOrder = 1, IsFeatured = true, DefaultCommissionRate = 11.00m }
                });
                context.SaveChanges();
            }

            // 6. Seed Featured Brands
            if (!context.Brands.Any())
            {
                context.Brands.AddRange(new[]
                {
                    new Brand { Name = "Apple", Slug = "apple", IsFeatured = true, DisplayOrder = 1 },
                    new Brand { Name = "Samsung", Slug = "samsung", IsFeatured = true, DisplayOrder = 2 },
                    new Brand { Name = "Xiaomi", Slug = "xiaomi", IsFeatured = true, DisplayOrder = 3 },
                    new Brand { Name = "Dell", Slug = "dell", IsFeatured = true, DisplayOrder = 4 },
                    new Brand { Name = "Sony", Slug = "sony", IsFeatured = true, DisplayOrder = 5 },
                    new Brand { Name = "Dawlance", Slug = "dawlance", IsFeatured = true, DisplayOrder = 6 }
                });
                context.SaveChanges();
            }

            // 7. Seed Configurable Homepage Sections
            if (!context.HomepageSections.Any())
            {
                context.HomepageSections.AddRange(new[]
                {
                    new HomepageSection { Title = "Flash Sales", SectionKey = "FlashSales", DisplayOrder = 1, MaxItemsToShow = 8, IsVisible = true },
                    new HomepageSection { Title = "Today's Mega Deals", SectionKey = "TodaysDeals", DisplayOrder = 2, MaxItemsToShow = 8, IsVisible = true },
                    new HomepageSection { Title = "Best-Selling Products", SectionKey = "BestSellers", DisplayOrder = 3, MaxItemsToShow = 8, IsVisible = true },
                    new HomepageSection { Title = "Trending Now", SectionKey = "Trending", DisplayOrder = 4, MaxItemsToShow = 8, IsVisible = true },
                    new HomepageSection { Title = "New Arrivals", SectionKey = "NewArrivals", DisplayOrder = 5, MaxItemsToShow = 8, IsVisible = true }
                });
                context.SaveChanges();
            }

            // 8. Seed Default Site Settings
            if (!context.SiteSettings.Any())
            {
                context.SiteSettings.AddRange(new[]
                {
                    new SiteSetting { SettingKey = "SiteName", SettingValue = "ShopZone Pakistan", Description = "Storefront display name" },
                    new SiteSetting { SettingKey = "DefaultCurrency", SettingValue = "PKR", Description = "Store currency code" },
                    new SiteSetting { SettingKey = "FreeShippingThresholdPkr", SettingValue = "3000", Description = "Minimum cart subtotal for free standard shipping" },
                    new SiteSetting { SettingKey = "DefaultCommissionPercent", SettingValue = "10.00", Description = "Fallback platform commission percentage" },
                    new SiteSetting { SettingKey = "SupportEmail", SettingValue = "care@shopzone.pk", Description = "Customer support contact email" },
                    new SiteSetting { SettingKey = "SupportPhone", SettingValue = "021-111-746-796", Description = "Customer helpline number" }
                });
                context.SaveChanges();
            }

            // 9. Seed Storefront Banners, Third-Party Sellers & Demo Catalogue
            SeedShowcaseCatalogue(context, userManager);
        }

        private static void SeedShowcaseCatalogue(ShopZoneDbContext context, UserManager<ApplicationUser> userManager)
        {
            if (!context.Banners.Any())
            {
                context.Banners.AddRange(new[]
                {
                    new Banner
                    {
                        Title = "Mega Yellow Friday Sale — Up to 45% OFF",
                        Subtitle = "Shop smartphones, laptops & home appliances with same-day Karachi & Lahore express delivery.",
                        ImageUrl = "https://placehold.co/1200x380/1E2028/FEEE00?text=SHOPZONE+YELLOW+DEALS+%E2%80%94+UP+TO+45%25+OFF",
                        TargetUrl = "/Catalog?dealsOnly=true",
                        PlacementZone = "HeroSlider",
                        DisplayOrder = 1,
                        IsActive = true
                    },
                    new Banner
                    {
                        Title = "Official Flagship Smartphones — PTA Approved",
                        Subtitle = "100% genuine warranty with Cash on Delivery & bank instalments across Pakistan.",
                        ImageUrl = "https://placehold.co/1200x380/FEEE00/1E2028?text=PTA+APPROVED+SMARTPHONES+%E2%80%94+EXPRESS+DELIVERY",
                        TargetUrl = "/Catalog/Category/smartphones",
                        PlacementZone = "HeroSlider",
                        DisplayOrder = 2,
                        IsActive = true
                    },
                    new Banner
                    {
                        Title = "Upgrade Your Kitchen & Home",
                        Subtitle = "Top inverter appliances and smart kitchen essentials starting from PKR 4,499.",
                        ImageUrl = "https://placehold.co/1200x380/2B303A/FFFFFF?text=HOME+%26+KITCHEN+FESTIVAL+%E2%80%94+FREE+SHIPPING",
                        TargetUrl = "/Catalog/Category/home-kitchen",
                        PlacementZone = "HeroSlider",
                        DisplayOrder = 3,
                        IsActive = true
                    }

                });
                context.SaveChanges();

                if (!context.Coupons.Any())
                {
                    context.Coupons.AddRange(new[]
                    {
                    new Coupon
                    {
                        Code = "WELCOME500",
                        Title = "PKR 500 Off First Order",
                        DiscountType = DiscountType.FixedAmount,
                        DiscountValue = 500m,
                        MinimumOrderAmountPkr = 2500m,
                        StartDate = DateTime.UtcNow.AddDays(-1),
                        EndDate = DateTime.UtcNow.AddMonths(6),
                        TotalUsageLimit = 1000,
                        PerCustomerLimit = 1,
                        IsActive = true
                    },
                    new Coupon
                    {
                        Code = "ZONE10",
                        Title = "10% Off (Up to PKR 5,000)",
                        DiscountType = DiscountType.Percentage,
                        DiscountValue = 10m,
                        MinimumOrderAmountPkr = 5000m,
                        MaxDiscountAmountPkr = 5000m,
                        StartDate = DateTime.UtcNow.AddDays(-1),
                        EndDate = DateTime.UtcNow.AddMonths(6),
                        TotalUsageLimit = 1000,
                        PerCustomerLimit = 2,
                        IsActive = true
                    }
                });
                    context.SaveChanges();
                }
            }

            // Create two verified third-party sellers for hybrid multi-seller offers
            var techHubEmail = "sales@techhubpk.com";
            var techHubUser = userManager.FindByEmail(techHubEmail);
            if (techHubUser == null)
            {
                techHubUser = new ApplicationUser
                {
                    UserName = techHubEmail,
                    Email = techHubEmail,
                    EmailConfirmed = true,
                    FullName = "Bilal Ahmed (TechHub)",
                    PhoneNumber = "03212223344",
                    IsActive = true
                };
                if (userManager.Create(techHubUser, "Seller@12345").Succeeded)
                {
                    userManager.AddToRole(techHubUser.Id, AppRoles.Seller);
                }
            }

            if (techHubUser != null && !context.Sellers.Any(s => s.StoreSlug == "techhub-pakistan"))
            {
                context.Sellers.Add(new Seller
                {
                    UserId = techHubUser.Id,
                    StoreName = "TechHub Pakistan",
                    StoreSlug = "techhub-pakistan",
                    LegalBusinessName = "TechHub Traders",
                    ContactEmail = techHubEmail,
                    ContactPhone = "03212223344",
                    BusinessAddress = "Shop 42, Saddar Electronics Market",
                    City = "Karachi",
                    Province = "Sindh",
                    StoreDescription = "Authorized mobile & computing reseller in Karachi.",
                    IsPlatformOwned = false,
                    ApprovalStatus = SellerApprovalStatus.Approved,
                    ApprovedAt = DateTime.UtcNow,
                    RatingAverage = 4.7m,
                    TotalReviews = 340,
                    IsFeatured = true
                });
                context.SaveChanges();
            }

            var metroStoreEmail = "info@metrolifestyle.pk";
            var metroUser = userManager.FindByEmail(metroStoreEmail);
            if (metroUser == null)
            {
                metroUser = new ApplicationUser
                {
                    UserName = metroStoreEmail,
                    Email = metroStoreEmail,
                    EmailConfirmed = true,
                    FullName = "Sara Khan (Metro Lifestyle)",
                    PhoneNumber = "03008887766",
                    IsActive = true
                };
                if (userManager.Create(metroUser, "Seller@12345").Succeeded)
                {
                    userManager.AddToRole(metroUser.Id, AppRoles.Seller);
                }
            }

            if (metroUser != null && !context.Sellers.Any(s => s.StoreSlug == "metro-lifestyle"))
            {
                context.Sellers.Add(new Seller
                {
                    UserId = metroUser.Id,
                    StoreName = "Metro Lifestyle",
                    StoreSlug = "metro-lifestyle",
                    LegalBusinessName = "Metro Lifestyle Enterprises",
                    ContactEmail = metroStoreEmail,
                    ContactPhone = "03008887766",
                    BusinessAddress = "MM Alam Road, Gulberg III",
                    City = "Lahore",
                    Province = "Punjab",
                    StoreDescription = "Curated fashion, wearables, and home accessories.",
                    IsPlatformOwned = false,
                    ApprovalStatus = SellerApprovalStatus.Approved,
                    ApprovedAt = DateTime.UtcNow,
                    RatingAverage = 4.6m,
                    TotalReviews = 215,
                    IsFeatured = true
                });
                context.SaveChanges();
            }

            if (context.Products.Any()) return;

            var shopZoneSeller = context.Sellers.First(s => s.IsPlatformOwned);
            var techHubSeller = context.Sellers.First(s => s.StoreSlug == "techhub-pakistan");
            var metroSeller = context.Sellers.First(s => s.StoreSlug == "metro-lifestyle");
            var khiHub = context.Warehouses.First(w => w.Code == "KHI-HUB-01");

            var catPhones = context.Categories.First(c => c.Slug == "smartphones");
            var catLaptops = context.Categories.First(c => c.Slug == "laptops-tablets");
            var catAudio = context.Categories.First(c => c.Slug == "smartwatches-audio");
            var catMen = context.Categories.First(c => c.Slug == "mens-clothing");
            var catKitchen = context.Categories.First(c => c.Slug == "kitchen-appliances");

            var brandSamsung = context.Brands.First(b => b.Slug == "samsung");
            var brandApple = context.Brands.First(b => b.Slug == "apple");
            var brandXiaomi = context.Brands.First(b => b.Slug == "xiaomi");
            var brandDell = context.Brands.First(b => b.Slug == "dell");
            var brandSony = context.Brands.First(b => b.Slug == "sony");
            var brandDawlance = context.Brands.First(b => b.Slug == "dawlance");

            var demoProducts = new[]
            {
                new { Name = "Samsung Galaxy S24 Ultra 5G (12GB/256GB) - PTA Approved", Slug = "samsung-galaxy-s24-ultra-256gb", Sku = "SZ-MOB-001", CatId = catPhones.Id, BrandId = (int?)brandSamsung.Id, Base = 399999m, Sale = (decimal?)364999m, Seller1 = shopZoneSeller.Id, Seller2 = (int?)techHubSeller.Id, Seller2Price = 369500m, Express = true, Featured = true, Trending = true, Sold = 142, Rating = 4.9m, Reviews = 68, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Galaxy+S24+Ultra" },
                new { Name = "Apple iPhone 15 Pro Max 256GB Natural Titanium - PTA Approved", Slug = "apple-iphone-15-pro-max-256gb", Sku = "SZ-MOB-002", CatId = catPhones.Id, BrandId = (int?)brandApple.Id, Base = 485000m, Sale = (decimal?)459999m, Seller1 = shopZoneSeller.Id, Seller2 = (int?)techHubSeller.Id, Seller2Price = 462000m, Express = true, Featured = true, Trending = true, Sold = 195, Rating = 4.9m, Reviews = 94, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=iPhone+15+Pro+Max" },
                new { Name = "Xiaomi Redmi Note 13 Pro (8GB/256GB) Midnight Black", Slug = "xiaomi-redmi-note-13-pro-256gb", Sku = "SZ-MOB-003", CatId = catPhones.Id, BrandId = (int?)brandXiaomi.Id, Base = 74999m, Sale = (decimal?)66499m, Seller1 = techHubSeller.Id, Seller2 = (int?)shopZoneSeller.Id, Seller2Price = 67999m, Express = true, Featured = true, Trending = false, Sold = 310, Rating = 4.7m, Reviews = 128, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Redmi+Note+13+Pro" },
                new { Name = "Dell XPS 13 Core i7 13th Gen 16GB RAM 512GB SSD Ultrabook", Slug = "dell-xps-13-core-i7-16gb", Sku = "SZ-LAP-001", CatId = catLaptops.Id, BrandId = (int?)brandDell.Id, Base = 345000m, Sale = (decimal?)319000m, Seller1 = shopZoneSeller.Id, Seller2 = (int?)null, Seller2Price = 0m, Express = true, Featured = true, Trending = true, Sold = 54, Rating = 4.8m, Reviews = 27, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Dell+XPS+13" },
                new { Name = "Sony WH-1000XM5 Wireless Noise Cancelling Headphones", Slug = "sony-wh-1000xm5-anc-headphones", Sku = "SZ-AUD-001", CatId = catAudio.Id, BrandId = (int?)brandSony.Id, Base = 98000m, Sale = (decimal?)84500m, Seller1 = shopZoneSeller.Id, Seller2 = (int?)metroSeller.Id, Seller2Price = 86900m, Express = true, Featured = true, Trending = true, Sold = 118, Rating = 4.9m, Reviews = 53, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Sony+WH-1000XM5" },
                new { Name = "Dawlance Digital Air Fryer Oven 12L - Matte Black", Slug = "dawlance-digital-air-fryer-12l", Sku = "SZ-KIT-001", CatId = catKitchen.Id, BrandId = (int?)brandDawlance.Id, Base = 32500m, Sale = (decimal?)26999m, Seller1 = shopZoneSeller.Id, Seller2 = (int?)metroSeller.Id, Seller2Price = 27500m, Express = true, Featured = false, Trending = true, Sold = 240, Rating = 4.6m, Reviews = 81, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Dawlance+Air+Fryer" },
                new { Name = "Men's Premium Cotton Slim-Fit Oxford Casual Shirt - Navy", Slug = "mens-premium-cotton-oxford-shirt-navy", Sku = "SZ-FSH-001", CatId = catMen.Id, BrandId = (int?)null, Base = 3999m, Sale = (decimal?)2499m, Seller1 = metroSeller.Id, Seller2 = (int?)null, Seller2Price = 0m, Express = false, Featured = false, Trending = true, Sold = 415, Rating = 4.5m, Reviews = 112, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Oxford+Casual+Shirt" },
                new { Name = "Apple Watch Series 9 GPS 45mm Midnight Aluminium Case", Slug = "apple-watch-series-9-45mm", Sku = "SZ-AUD-002", CatId = catAudio.Id, BrandId = (int?)brandApple.Id, Base = 135000m, Sale = (decimal?)121999m, Seller1 = shopZoneSeller.Id, Seller2 = (int?)techHubSeller.Id, Seller2Price = 124500m, Express = true, Featured = true, Trending = false, Sold = 89, Rating = 4.8m, Reviews = 41, Img = "https://placehold.co/500x500/FFFFFF/1E2028?text=Apple+Watch+S9" }
            };

            foreach (var item in demoProducts)
            {
                var product = new Product
                {
                    Name = item.Name,
                    Slug = item.Slug,
                    MasterSku = item.Sku,
                    CategoryId = item.CatId,
                    BrandId = item.BrandId,
                    ShortDescription = $"Official {item.Name} available on ShopZone Pakistan with fast nationwide shipping.",
                    FullDescription = $"<p>Experience authentic quality with <strong>{item.Name}</strong>. Backed by ShopZone Buyer Protection, easy 7-day returns, and verified seller fulfilment across Karachi, Lahore, Islamabad, and all major cities in Pakistan.</p>",
                    BasePricePkr = item.Base,
                    Status = ProductStatus.Active,
                    IsFeatured = item.Featured,
                    IsTrending = item.Trending,
                    TotalSoldCount = item.Sold,
                    AverageRating = item.Rating,
                    ReviewCount = item.Reviews,
                    MetaTitle = $"{item.Name} Price in Pakistan | ShopZone",
                    MetaDescription = $"Buy {item.Name} online in Pakistan at best PKR price on ShopZone."
                };

                context.Products.Add(product);
                context.SaveChanges();

                context.ProductImages.Add(new ProductImage
                {
                    ProductId = product.Id,
                    ImageUrl = item.Img,
                    AltText = item.Name,
                    IsPrimary = true,
                    DisplayOrder = 1
                });

                // Primary Buy Box Offer
                var primaryOffer = new SellerOffer
                {
                    ProductId = product.Id,
                    SellerId = item.Seller1,
                    SellerSku = $"{item.Sku}-S1",
                    Condition = OfferCondition.New,
                    RegularPricePkr = item.Base,
                    SalePricePkr = item.Sale,
                    IsExpressFulfilled = item.Express,
                    EstimatedDeliveryMinDays = item.Express ? 1 : 2,
                    EstimatedDeliveryMaxDays = item.Express ? 2 : 5,
                    FreeShipping = (item.Sale ?? item.Base) >= 3000m,
                    ShippingFeePkr = (item.Sale ?? item.Base) >= 3000m ? 0m : 250m,
                    WarrantyInfo = "1 Year Official Brand Warranty",
                    IsActive = true,
                    IsBuyBoxWinner = true
                };
                context.SellerOffers.Add(primaryOffer);
                context.SaveChanges();

                context.InventoryItems.Add(new InventoryItem
                {
                    SellerOfferId = primaryOffer.Id,
                    WarehouseId = khiHub.Id,
                    QuantityOnHand = 40,
                    ReservedQuantity = 0,
                    LowStockThreshold = 5
                });

                // Optional Second Competing Seller Offer (Hybrid Multi-Seller Catalogue)
                if (item.Seller2.HasValue)
                {
                    var secondOffer = new SellerOffer
                    {
                        ProductId = product.Id,
                        SellerId = item.Seller2.Value,
                        SellerSku = $"{item.Sku}-S2",
                        Condition = OfferCondition.New,
                        RegularPricePkr = item.Base,
                        SalePricePkr = item.Seller2Price,
                        IsExpressFulfilled = false,
                        EstimatedDeliveryMinDays = 2,
                        EstimatedDeliveryMaxDays = 4,
                        FreeShipping = true,
                        WarrantyInfo = "1 Year Seller & Brand Warranty",
                        IsActive = true,
                        IsBuyBoxWinner = false
                    };
                    context.SellerOffers.Add(secondOffer);
                    context.SaveChanges();

                    context.InventoryItems.Add(new InventoryItem
                    {
                        SellerOfferId = secondOffer.Id,
                        WarehouseId = khiHub.Id,
                        QuantityOnHand = 18,
                        ReservedQuantity = 0,
                        LowStockThreshold = 3
                    });
                }

                context.SaveChanges();
            }
        }
    }
}