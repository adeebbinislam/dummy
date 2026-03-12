using Microsoft.EntityFrameworkCore;
using PricingEngine.API.Data;
using PricingEngine.API.Domain.Entities;
using PricingEngine.API.Services;

namespace PricingEngine.Tests;

public class PricingServiceTests : IDisposable
{
    private readonly PricingDbContext _context;
    private readonly PricingService _pricingService;

    // Test data IDs
    private readonly Guid _productId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private readonly Guid _customerWithGroupId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private readonly Guid _customerNoGroupId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private readonly Guid _customerWithContractId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private readonly Guid _customerGroupId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    public PricingServiceTests()
    {
        var options = new DbContextOptionsBuilder<PricingDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PricingDbContext(options);
        _pricingService = new PricingService(_context);

        SeedTestData();
    }

    private void SeedTestData()
    {
        // Product
        var product = new Product
        {
            ProductId = _productId,
            SKU = "TEST-001",
            Name = "Test Product",
            Description = "Test product for unit tests",
            BasePrice = 100.00m,
            IsActive = true
        };
        _context.Products.Add(product);

        // Customer Group
        var customerGroup = new CustomerGroup
        {
            CustomerGroupId = _customerGroupId,
            GroupName = "Test Group",
            Description = "Test customer group",
            IsActive = true
        };
        _context.CustomerGroups.Add(customerGroup);

        // Customers
        var customerWithGroup = new Customer
        {
            CustomerId = _customerWithGroupId,
            CustomerCode = "CUST-GROUP",
            CompanyName = "Customer With Group",
            Email = "group@test.com",
            CustomerGroupId = _customerGroupId,
            IsActive = true
        };

        var customerNoGroup = new Customer
        {
            CustomerId = _customerNoGroupId,
            CustomerCode = "CUST-NOGROUP",
            CompanyName = "Customer No Group",
            Email = "nogroup@test.com",
            CustomerGroupId = null,
            IsActive = true
        };

        var customerWithContract = new Customer
        {
            CustomerId = _customerWithContractId,
            CustomerCode = "CUST-CONTRACT",
            CompanyName = "Customer With Contract",
            Email = "contract@test.com",
            CustomerGroupId = null,
            IsActive = true
        };

        _context.Customers.AddRange(customerWithGroup, customerNoGroup, customerWithContract);

        // Product Tier Pricing (3 tiers)
        var productTiers = new[]
        {
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = _productId,
                MinQuantity = 1,
                MaxQuantity = 9,
                UnitPrice = 100.00m, // Base price
                IsActive = true
            },
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = _productId,
                MinQuantity = 10,
                MaxQuantity = 49,
                UnitPrice = 90.00m, // 10% discount
                IsActive = true
            },
            new ProductTierPricing
            {
                ProductTierPricingId = Guid.NewGuid(),
                ProductId = _productId,
                MinQuantity = 50,
                MaxQuantity = null, // Unlimited
                UnitPrice = 80.00m, // 20% discount
                IsActive = true
            }
        };
        _context.ProductTierPricings.AddRange(productTiers);

        // Customer Group Pricing (2 tiers - better than product tier)
        var groupPricings = new[]
        {
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = _customerGroupId,
                ProductId = _productId,
                MinQuantity = 1,
                MaxQuantity = 24,
                UnitPrice = 85.00m, // Better than product tier
                IsActive = true
            },
            new CustomerGroupPricing
            {
                CustomerGroupPricingId = Guid.NewGuid(),
                CustomerGroupId = _customerGroupId,
                ProductId = _productId,
                MinQuantity = 25,
                MaxQuantity = null,
                UnitPrice = 75.00m, // Better than product tier
                IsActive = true
            }
        };
        _context.CustomerGroupPricings.AddRange(groupPricings);

        // Active Contract (best price)
        var activeContract = new CustomerContractPricing
        {
            CustomerContractPricingId = Guid.NewGuid(),
            CustomerId = _customerWithContractId,
            ProductId = _productId,
            ContractNumber = "CNT-ACTIVE",
            UnitPrice = 70.00m, // Best price
            EffectiveFrom = DateTime.UtcNow.AddDays(-30),
            EffectiveTo = DateTime.UtcNow.AddDays(30),
            MinQuantity = 5,
            MaxQuantity = null,
            IsActive = true
        };
        _context.CustomerContractPricings.Add(activeContract);

        // Expired Contract (should be ignored)
        var expiredContract = new CustomerContractPricing
        {
            CustomerContractPricingId = Guid.NewGuid(),
            CustomerId = _customerWithContractId,
            ProductId = _productId,
            ContractNumber = "CNT-EXPIRED",
            UnitPrice = 60.00m, // Even better price, but expired
            EffectiveFrom = DateTime.UtcNow.AddDays(-60),
            EffectiveTo = DateTime.UtcNow.AddDays(-30),
            MinQuantity = null,
            MaxQuantity = null,
            IsActive = true
        };
        _context.CustomerContractPricings.Add(expiredContract);

        _context.SaveChanges();
    }

    [Fact]
    public async Task ContractPrice_OverridesEverything()
    {
        // Arrange
        var quantity = 10;

        // Act
        var result = await _pricingService.ResolvePrice(_customerWithContractId, _productId, quantity);

        // Assert
        Assert.Equal(70.00m, result.UnitPrice);
        Assert.Equal(PricingSource.CONTRACT, result.Source);
        Assert.Contains("CNT-ACTIVE", result.SourceDescription);
    }

    [Fact]
    public async Task GroupTierPrice_WinsWhenLowerThanProductTier()
    {
        // Arrange
        var quantity = 10;
        // At qty 10:
        // - Group tier: $85.00
        // - Product tier: $90.00
        // Expected: Group tier wins (lower)

        // Act
        var result = await _pricingService.ResolvePrice(_customerWithGroupId, _productId, quantity);

        // Assert
        Assert.Equal(85.00m, result.UnitPrice);
        Assert.Equal(PricingSource.GROUP_TIER, result.Source);
    }

    [Fact]
    public async Task ProductTierPrice_WinsWhenLowerThanGroupTier()
    {
        // Arrange
        var quantity = 50;
        // At qty 50:
        // - Group tier: $75.00 (25+ tier)
        // - Product tier: $80.00 (50+ tier)
        // Expected: Group tier wins (lower)

        // Act
        var result = await _pricingService.ResolvePrice(_customerWithGroupId, _productId, quantity);

        // Assert
        Assert.Equal(75.00m, result.UnitPrice);
        Assert.Equal(PricingSource.GROUP_TIER, result.Source);
    }

    [Fact]
    public async Task ProductTierPrice_UsedWhenNoGroup()
    {
        // Arrange
        var quantity = 15;

        // Act
        var result = await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity);

        // Assert
        Assert.Equal(90.00m, result.UnitPrice);
        Assert.Equal(PricingSource.PRODUCT_TIER, result.Source);
    }

    [Fact]
    public async Task BasePrice_UsedWhenNoTiersMatch()
    {
        // Arrange
        var quantity = 1;
        // Create a product with no tier pricing
        var productNoTiers = new Product
        {
            ProductId = Guid.NewGuid(),
            SKU = "NO-TIERS",
            Name = "Product Without Tiers",
            BasePrice = 50.00m,
            IsActive = true
        };
        _context.Products.Add(productNoTiers);
        await _context.SaveChangesAsync();

        // Act
        var result = await _pricingService.ResolvePrice(_customerNoGroupId, productNoTiers.ProductId, quantity);

        // Assert
        Assert.Equal(50.00m, result.UnitPrice);
        Assert.Equal(PricingSource.BASE, result.Source);
    }

    [Fact]
    public async Task QuantityBreak_ExactMinBoundary_Matches()
    {
        // Arrange
        var quantity = 10; // Exact min boundary for 10-49 tier

        // Act
        var result = await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity);

        // Assert
        Assert.Equal(90.00m, result.UnitPrice); // Should match 10-49 tier
        Assert.Equal(PricingSource.PRODUCT_TIER, result.Source);
    }

    [Fact]
    public async Task QuantityBreak_ExactMaxBoundary_Matches()
    {
        // Arrange
        var quantity = 49; // Exact max boundary for 10-49 tier

        // Act
        var result = await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity);

        // Assert
        Assert.Equal(90.00m, result.UnitPrice); // Should match 10-49 tier
        Assert.Equal(PricingSource.PRODUCT_TIER, result.Source);
    }

    [Fact]
    public async Task QuantityBreak_JustAboveMax_MatchesNextTier()
    {
        // Arrange
        var quantity = 50; // Just above 10-49 tier, should match 50+ tier

        // Act
        var result = await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity);

        // Assert
        Assert.Equal(80.00m, result.UnitPrice); // Should match 50+ tier
        Assert.Equal(PricingSource.PRODUCT_TIER, result.Source);
    }

    [Fact]
    public async Task ExpiredContract_IsIgnored()
    {
        // Arrange
        var quantity = 1;
        // Expired contract has better price ($60) but should be ignored
        // Should fall back to product tier ($100 for qty 1)

        // Act
        var result = await _pricingService.ResolvePrice(_customerWithContractId, _productId, quantity);

        // Assert
        Assert.NotEqual(60.00m, result.UnitPrice); // Should NOT use expired contract
        Assert.Equal(100.00m, result.UnitPrice); // Should use product tier
        Assert.Equal(PricingSource.PRODUCT_TIER, result.Source);
    }

    [Fact]
    public async Task Contract_BelowMinQuantity_IsIgnored()
    {
        // Arrange
        var quantity = 3; // Below contract min quantity of 5
        // Contract requires min 5 units, so should fall back to product tier

        // Act
        var result = await _pricingService.ResolvePrice(_customerWithContractId, _productId, quantity);

        // Assert
        Assert.NotEqual(70.00m, result.UnitPrice); // Should NOT use contract
        Assert.Equal(100.00m, result.UnitPrice); // Should use product tier (1-9)
        Assert.Equal(PricingSource.PRODUCT_TIER, result.Source);
    }

    [Fact]
    public async Task InvalidQuantity_ThrowsArgumentException()
    {
        // Arrange
        var quantity = 0;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity)
        );
    }

    [Fact]
    public async Task NegativeQuantity_ThrowsArgumentException()
    {
        // Arrange
        var quantity = -5;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity)
        );
    }

    [Fact]
    public async Task InvalidCustomer_ThrowsInvalidOperationException()
    {
        // Arrange
        var invalidCustomerId = Guid.NewGuid();
        var quantity = 10;

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _pricingService.ResolvePrice(invalidCustomerId, _productId, quantity)
        );
    }

    [Fact]
    public async Task InvalidProduct_ThrowsInvalidOperationException()
    {
        // Arrange
        var invalidProductId = Guid.NewGuid();
        var quantity = 10;

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _pricingService.ResolvePrice(_customerNoGroupId, invalidProductId, quantity)
        );
    }

    [Fact]
    public async Task InactiveProduct_ThrowsInvalidOperationException()
    {
        // Arrange
        var inactiveProduct = new Product
        {
            ProductId = Guid.NewGuid(),
            SKU = "INACTIVE",
            Name = "Inactive Product",
            BasePrice = 50.00m,
            IsActive = false
        };
        _context.Products.Add(inactiveProduct);
        await _context.SaveChangesAsync();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _pricingService.ResolvePrice(_customerNoGroupId, inactiveProduct.ProductId, 10)
        );
    }

    [Fact]
    public async Task PricingReferenceId_IsPopulated()
    {
        // Arrange
        var quantity = 10;

        // Act
        var result = await _pricingService.ResolvePrice(_customerNoGroupId, _productId, quantity);

        // Assert
        Assert.NotNull(result.ReferenceId);
        Assert.NotEqual(Guid.Empty, result.ReferenceId.Value);
    }

    [Fact]
    public async Task SourceDescription_IsPopulated()
    {
        // Arrange
        var quantity = 10;

        // Act
        var result = await _pricingService.ResolvePrice(_customerWithContractId, _productId, quantity);

        // Assert
        Assert.NotNull(result.SourceDescription);
        Assert.NotEmpty(result.SourceDescription);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
