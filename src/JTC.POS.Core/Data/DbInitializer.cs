using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Data;

public static class DbInitializer
{
    public static void Initialize(JtcPosDbContext context)
    {
        context.Database.EnsureCreated();

        // Seed Roles
        if (!context.Roles.Any())
        {
            var roles = new List<Role>
            {
                new Role { RoleName = "Admin", Description = "Full system access", Permissions = "All", CreatedAt = DateTime.Now },
                new Role { RoleName = "Manager", Description = "Manage sales and inventory", Permissions = "Manage", CreatedAt = DateTime.Now },
                new Role { RoleName = "Cashier", Description = "Process sales only", Permissions = "Sales", CreatedAt = DateTime.Now }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }

        // Seed Users
        if (!context.Users.Any())
        {
            var adminRole = context.Roles.FirstOrDefault(r => r.RoleName == "Admin");
            
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FullName = "System Administrator",
                Email = "admin@jtcpos.com",
                RoleId = adminRole?.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(adminUser);
            context.SaveChanges();
        }

        // Seed Price Tiers
        if (!context.PriceTiers.Any())
        {
            var tiers = new List<PriceTier>
            {
                new PriceTier { TierName = "Retail", DisplayName = "Retail", Description = "Walking customers", DiscountPercent = 0, IsActive = true, CreatedAt = DateTime.Now },
                new PriceTier { TierName = "Wholesaler", DisplayName = "Wholesaler", Description = "Shopkeepers", DiscountPercent = 10, IsActive = true, CreatedAt = DateTime.Now },
                new PriceTier { TierName = "Salesman", DisplayName = "Salesman", Description = "Sales representatives", DiscountPercent = 15, IsActive = true, CreatedAt = DateTime.Now }
            };
            context.PriceTiers.AddRange(tiers);
            context.SaveChanges();
        }

        // Seed Categories
        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new Category { CategoryName = "Mobile Phones", Description = "Smartphones and feature phones", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Chargers", Description = "Mobile chargers and adapters", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Cables", Description = "USB and charging cables", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Headphones", Description = "Earphones and headsets", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Cases & Covers", Description = "Mobile phone cases", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Screen Protectors", Description = "Tempered glass and films", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Power Banks", Description = "Portable chargers", IsActive = true, CreatedAt = DateTime.Now },
                new Category { CategoryName = "Accessories", Description = "Other mobile accessories", IsActive = true, CreatedAt = DateTime.Now }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();
        }

        // Seed Products
        if (!context.Products.Any())
        {
            var categories = context.Categories.ToList();
            var chargers = categories.First(c => c.CategoryName == "Chargers");
            var cables = categories.First(c => c.CategoryName == "Cables");
            var headphones = categories.First(c => c.CategoryName == "Headphones");
            var cases = categories.First(c => c.CategoryName == "Cases & Covers");
            var screens = categories.First(c => c.CategoryName == "Screen Protectors");
            var powerBanks = categories.First(c => c.CategoryName == "Power Banks");

            var products = new List<Product>
            {
                // Chargers
                new Product { SKU = "CHG-001", Barcode = "8901234567890", DisplayName = "Samsung Fast Charger 25W", SaleName = "Samsung 25W Charger", CategoryId = chargers.CategoryId, PurchasePrice = 450, RetailPrice = 850, WholesalerPrice = 700, SalesmanPrice = 650, StockQuantity = 50, ReorderLevel = 10, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "CHG-002", Barcode = "8901234567891", DisplayName = "iPhone 20W USB-C Charger", SaleName = "iPhone 20W Charger", CategoryId = chargers.CategoryId, PurchasePrice = 600, RetailPrice = 1200, WholesalerPrice = 950, SalesmanPrice = 850, StockQuantity = 35, ReorderLevel = 8, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "CHG-003", Barcode = "8901234567892", DisplayName = "Anker 65W GaN Charger", SaleName = "Anker 65W Charger", CategoryId = chargers.CategoryId, PurchasePrice = 1200, RetailPrice = 2500, WholesalerPrice = 2100, SalesmanPrice = 1900, StockQuantity = 20, ReorderLevel = 5, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "CHG-004", Barcode = "8901234567893", DisplayName = "Universal Car Charger 2-Port", SaleName = "Car Charger 2-Port", CategoryId = chargers.CategoryId, PurchasePrice = 200, RetailPrice = 450, WholesalerPrice = 350, SalesmanPrice = 300, StockQuantity = 100, ReorderLevel = 20, IsActive = true, CreatedAt = DateTime.Now },
                
                // Cables
                new Product { SKU = "CBL-001", Barcode = "8901234567894", DisplayName = "USB-C to USB-C Cable 1m", SaleName = "USB-C Cable 1m", CategoryId = cables.CategoryId, PurchasePrice = 80, RetailPrice = 250, WholesalerPrice = 180, SalesmanPrice = 150, StockQuantity = 200, ReorderLevel = 50, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "CBL-002", Barcode = "8901234567895", DisplayName = "Lightning Cable 1m", SaleName = "iPhone Cable 1m", CategoryId = cables.CategoryId, PurchasePrice = 120, RetailPrice = 350, WholesalerPrice = 250, SalesmanPrice = 200, StockQuantity = 150, ReorderLevel = 40, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "CBL-003", Barcode = "8901234567896", DisplayName = "Micro USB Cable 1.5m", SaleName = "Micro USB 1.5m", CategoryId = cables.CategoryId, PurchasePrice = 50, RetailPrice = 150, WholesalerPrice = 100, SalesmanPrice = 80, StockQuantity = 300, ReorderLevel = 60, IsActive = true, CreatedAt = DateTime.Now },
                
                // Headphones
                new Product { SKU = "HP-001", Barcode = "8901234567897", DisplayName = "Samsung Galaxy Buds Pro", SaleName = "Galaxy Buds Pro", CategoryId = headphones.CategoryId, PurchasePrice = 8000, RetailPrice = 15000, WholesalerPrice = 12500, SalesmanPrice = 11000, StockQuantity = 15, ReorderLevel = 5, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "HP-002", Barcode = "8901234567898", DisplayName = "JBL Tune 510BT Headphones", SaleName = "JBL Tune 510BT", CategoryId = headphones.CategoryId, PurchasePrice = 2500, RetailPrice = 4500, WholesalerPrice = 3800, SalesmanPrice = 3400, StockQuantity = 25, ReorderLevel = 8, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "HP-003", Barcode = "8901234567899", DisplayName = "Wired Earphones with Mic", SaleName = "Wired Earphones", CategoryId = headphones.CategoryId, PurchasePrice = 100, RetailPrice = 350, WholesalerPrice = 250, SalesmanPrice = 200, StockQuantity = 150, ReorderLevel = 30, IsActive = true, CreatedAt = DateTime.Now },
                
                // Cases
                new Product { SKU = "CASE-001", Barcode = "8901234567900", DisplayName = "iPhone 15 Pro Silicone Case", SaleName = "iPhone 15 Pro Case", CategoryId = cases.CategoryId, PurchasePrice = 150, RetailPrice = 450, WholesalerPrice = 350, SalesmanPrice = 280, StockQuantity = 80, ReorderLevel = 20, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "CASE-002", Barcode = "8901234567901", DisplayName = "Samsung S24 Clear Case", SaleName = "S24 Clear Case", CategoryId = cases.CategoryId, PurchasePrice = 100, RetailPrice = 350, WholesalerPrice = 250, SalesmanPrice = 200, StockQuantity = 60, ReorderLevel = 15, IsActive = true, CreatedAt = DateTime.Now },
                
                // Screen Protectors
                new Product { SKU = "SP-001", Barcode = "8901234567902", DisplayName = "iPhone 15 Tempered Glass 9H", SaleName = "iPhone 15 Glass", CategoryId = screens.CategoryId, PurchasePrice = 50, RetailPrice = 200, WholesalerPrice = 130, SalesmanPrice = 100, StockQuantity = 200, ReorderLevel = 50, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "SP-002", Barcode = "8901234567903", DisplayName = "Samsung S24 Privacy Screen", SaleName = "S24 Privacy Glass", CategoryId = screens.CategoryId, PurchasePrice = 80, RetailPrice = 300, WholesalerPrice = 200, SalesmanPrice = 160, StockQuantity = 100, ReorderLevel = 25, IsActive = true, CreatedAt = DateTime.Now },
                
                // Power Banks
                new Product { SKU = "PB-001", Barcode = "8901234567904", DisplayName = "Xiaomi 20000mAh Power Bank", SaleName = "Xiaomi 20000mAh", CategoryId = powerBanks.CategoryId, PurchasePrice = 1500, RetailPrice = 2800, WholesalerPrice = 2400, SalesmanPrice = 2100, StockQuantity = 30, ReorderLevel = 10, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "PB-002", Barcode = "8901234567905", DisplayName = "Anker 10000mAh Slim Power Bank", SaleName = "Anker 10000mAh", CategoryId = powerBanks.CategoryId, PurchasePrice = 1000, RetailPrice = 2000, WholesalerPrice = 1650, SalesmanPrice = 1450, StockQuantity = 40, ReorderLevel = 12, IsActive = true, CreatedAt = DateTime.Now },
                new Product { SKU = "PB-003", Barcode = "8901234567906", DisplayName = "Mini 5000mAh Power Bank", SaleName = "Mini 5000mAh", CategoryId = powerBanks.CategoryId, PurchasePrice = 400, RetailPrice = 850, WholesalerPrice = 700, SalesmanPrice = 600, StockQuantity = 70, ReorderLevel = 20, IsActive = true, CreatedAt = DateTime.Now }
            };
            context.Products.AddRange(products);
            context.SaveChanges();
        }

        // Seed Customers
        if (!context.Customers.Any())
        {
            var retailTier = context.PriceTiers.FirstOrDefault(t => t.DisplayName == "Retail");
            var wholesaleTier = context.PriceTiers.FirstOrDefault(t => t.DisplayName == "Wholesaler");
            var salesmanTier = context.PriceTiers.FirstOrDefault(t => t.DisplayName == "Salesman");

            var customers = new List<Customer>
            {
                new Customer { CustomerName = "Walk-in Customer", Phone = "0000000000", PriceTierId = retailTier?.PriceTierId, CreditLimit = 0, CurrentBalance = 0, IsActive = true, CreatedAt = DateTime.Now },
                new Customer { CustomerName = "Ali Mobile Shop", Phone = "03001234567", Address = "Shop 5, Main Market", City = "Lahore", PriceTierId = wholesaleTier?.PriceTierId, CreditLimit = 50000, CurrentBalance = 15000, IsActive = true, CreatedAt = DateTime.Now },
                new Customer { CustomerName = "Hassan Electronics", Phone = "03009876543", Address = "Shop 12, City Center", City = "Lahore", PriceTierId = wholesaleTier?.PriceTierId, CreditLimit = 100000, CurrentBalance = 35000, IsActive = true, CreatedAt = DateTime.Now },
                new Customer { CustomerName = "Ahmed (Salesman)", Phone = "03331112233", City = "Lahore", PriceTierId = salesmanTier?.PriceTierId, CreditLimit = 25000, CurrentBalance = 8000, IsActive = true, CreatedAt = DateTime.Now },
                new Customer { CustomerName = "Usman Mobile Zone", Phone = "03214567890", Address = "Shop 8, Mall Road", City = "Rawalpindi", PriceTierId = wholesaleTier?.PriceTierId, CreditLimit = 75000, CurrentBalance = 0, IsActive = true, CreatedAt = DateTime.Now }
            };
            context.Customers.AddRange(customers);
            context.SaveChanges();
        }
    }
}
