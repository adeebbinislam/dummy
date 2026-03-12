using PricingEngine.API.Domain.Entities;

namespace PricingEngine.API.Data;

public static class SeedData
{
    public static void Initialize(PricingDbContext context)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Check if data already exists
        if (context.Products.Any())
        {
            return; // Database has been seeded
        }

        // Seed Products
        var products = new[]
        {
            new Product
            {
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                SKU = "WIDGET-A-001",
                Name = "Premium Widget A",
                Description = "High-quality widget for industrial use",
                BasePrice = 100.00m,
                IsActive = true
            },
            new Product
            {
                ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                SKU = "WIDGET-B-002",
                Name = "Standard Widget B",
                Description = "Standard widget for general purposes",
                BasePrice = 75.00m,
                IsActive = true
            },
            new Product
            {
                ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                SKU = "GADGET-C-003",
                Name = "Professional Gadget C",
                Description = "Professional-grade gadget with advanced features",
                BasePrice = 150.00m,
                IsActive = true
            },
            new Product
            {
                ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                SKU = "TOOL-D-004",
                Name = "Essential Tool D",
                Description = "Essential tool for daily operations",
                BasePrice = 50.00m,
                IsActive = true
            },
            new Product
            {
                ProductId = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                SKU = "COMPONENT-E-005",
                Name = "Precision Component E",
                Description = "High-precision component for specialized applications",
                BasePrice = 200.00m,
                IsActive = true
            }
        };
        context.Products.AddRange(products);

        // Seed Customer Groups
        var customerGroups = new[]
        {
            new CustomerGroup
            {
                CustomerGroupId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                GroupName = "Gold Partners",
                Description = "Premium partners with volume discounts",
                IsActive = true
            },
            new CustomerGroup
            {
                CustomerGroupId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                GroupName = "Silver Distributors",
                Description = "Regional distributors with standard discounts",
                IsActive = true
            }
        };
        context.CustomerGroups.AddRange(customerGroups);

        // Seed Customers
        var customers = new[]
        {
            new Customer
            {
                CustomerId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                CustomerCode = "CUST-001",
                CompanyName = "Acme Corporation",
                Email = "orders@acmecorp.com",
                Phone = "+1-555-0101",
                CustomerGroupId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), // Gold Partners
                IsActive = true
            },
            new Customer
            {
                CustomerId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                CustomerCode = "CUST-002",
                CompanyName = "TechStart Industries",
                Email = "purchasing@techstart.com",
                Phone = "+1-555-0102",
                CustomerGroupId = null, // No group - will use product tier or base price
                IsActive = true
            },
            new Customer
            {
                CustomerId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                CustomerCode = "CUST-003",
                CompanyName = "Global Supply Co",
                Email = "orders@globalsupply.com",
                Phone = "+1-555-0103",
                CustomerGroupId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), // Silver Distributors
                IsActive = true
            },
            new Customer
            {
                CustomerId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                CustomerCode = "CUST-004",
                CompanyName = "Enterprise Solutions Ltd",
                Email = "procurement@enterprisesol.com",
                Phone = "+1-555-0104",
                CustomerGroupId = null, // No group, but has contract pricing
                IsActive = true
            }
        };
        context.Customers.AddRange(customers);

        // Seed Product Tier Pricing (quantity breaks available to all customers)
        var productTierPricings = new[]
        {
            // Widget A - 3 tiers
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                MinQuantity = 1,
                MaxQuantity = 9,
                UnitPrice = 100.00m, // Base price
                IsActive = true
            },
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                MinQuantity = 10,
                MaxQuantity = 49,
                UnitPrice = 90.00m, // 10% discount
                IsActive = true
            },
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                MinQuantity = 50,
                MaxQuantity = null, // Unlimited
                UnitPrice = 80.00m, // 20% discount
                IsActive = true
            },
            // Widget B - 2 tiers
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                MinQuantity = 1,
                MaxQuantity = 24,
                UnitPrice = 75.00m, // Base price
                IsActive = true
            },
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                MinQuantity = 25,
                MaxQuantity = null,
                UnitPrice = 65.00m, // ~13% discount
                IsActive = true
            },
            // Gadget C - 1 tier (bulk discount only)
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                MinQuantity = 100,
                MaxQuantity = null,
                UnitPrice = 130.00m, // ~13% discount for bulk
                IsActive = true
            }
        };
        context.ProductTierPricings.AddRange(productTierPricings);

        // Seed Customer Group Pricing (special pricing for groups)
        var customerGroupPricings = new[]
        {
            // Gold Partners - Widget A (better than product tier)
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                MinQuantity = 1,
                MaxQuantity = 24,
                UnitPrice = 85.00m, // Better than product tier
                IsActive = true
            },
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                MinQuantity = 25,
                MaxQuantity = null,
                UnitPrice = 75.00m, // 25% discount for Gold Partners
                IsActive = true
            },
            // Gold Partners - Gadget C
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                MinQuantity = 1,
                MaxQuantity = null,
                UnitPrice = 135.00m, // 10% discount
                IsActive = true
            },
            // Silver Distributors - Widget B
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                MinQuantity = 1,
                MaxQuantity = 49,
                UnitPrice = 70.00m,
                IsActive = true
            },
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                MinQuantity = 50,
                MaxQuantity = null,
                UnitPrice = 60.00m, // 20% discount
                IsActive = true
            }
        };
        context.CustomerGroupPricings.AddRange(customerGroupPricings);

        // Seed Customer Contract Pricing (highest priority - always wins)
        var customerContractPricings = new[]
        {
            // Enterprise Solutions Ltd - Special contract for Widget A
            new CustomerContractPricing
            {
                CustomerContractPricingId = Guid.NewGuid(),
                CustomerId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                ContractNumber = "CNT-2026-001",
                UnitPrice = 70.00m, // Best price - 30% discount
                EffectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EffectiveTo = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                MinQuantity = 5, // Minimum order quantity
                MaxQuantity = null,
                IsActive = true
            },
            // Acme Corporation - Contract for Tool D (even though they're in Gold Partners group)
            new CustomerContractPricing
            {
                CustomerContractPricingId = Guid.NewGuid(),
                CustomerId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ContractNumber = "CNT-2026-002",
                UnitPrice = 40.00m, // 20% discount
                EffectiveFrom = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                EffectiveTo = null, // No expiry
                MinQuantity = null,
                MaxQuantity = null,
                IsActive = true
            },
            // Global Supply Co - Contract for Component E
            new CustomerContractPricing
            {
                CustomerContractPricingId = Guid.NewGuid(),
                CustomerId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                ProductId = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                ContractNumber = "CNT-2026-003",
                UnitPrice = 180.00m, // 10% discount
                EffectiveFrom = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                EffectiveTo = new DateTime(2026, 6, 30, 23, 59, 59, DateTimeKind.Utc),
                MinQuantity = 10,
                MaxQuantity = 100,
                IsActive = true
            }
        };
        context.CustomerContractPricings.AddRange(customerContractPricings);

        // Seed Product Inventory
        var productInventories = new[]
        {
            new ProductInventory
            {
                ProductInventoryId = Guid.NewGuid(),
                ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                QuantityOnHand = 500,
                ReorderLevel = 100,
                LastUpdated = DateTime.UtcNow
            },
            new ProductInventory
            {
                ProductInventoryId = Guid.NewGuid(),
                ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                QuantityOnHand = 750,
                ReorderLevel = 150,
                LastUpdated = DateTime.UtcNow
            },
            new ProductInventory
            {
                ProductInventoryId = Guid.NewGuid(),
                ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                QuantityOnHand = 300,
                ReorderLevel = 50,
                LastUpdated = DateTime.UtcNow
            },
            new ProductInventory
            {
                ProductInventoryId = Guid.NewGuid(),
                ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                QuantityOnHand = 1000,
                ReorderLevel = 200,
                LastUpdated = DateTime.UtcNow
            },
            new ProductInventory
            {
                ProductInventoryId = Guid.NewGuid(),
                ProductId = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                QuantityOnHand = 150,
                ReorderLevel = 30,
                LastUpdated = DateTime.UtcNow
            }
        };
        context.ProductInventories.AddRange(productInventories);

        // Save all changes
        context.SaveChanges();
    }
}
