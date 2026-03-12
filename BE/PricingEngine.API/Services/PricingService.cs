using Microsoft.EntityFrameworkCore;
using PricingEngine.API.Data;
using PricingEngine.API.Domain.Entities;

namespace PricingEngine.API.Services;

public class PricingService : IPricingService
{
    private readonly PricingDbContext _context;

    public PricingService(PricingDbContext context)
    {
        _context = context;
    }

    public async Task<PricingResult> ResolvePrice(Guid customerId, Guid productId, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
        }

        var currentDate = DateTime.UtcNow;

        // Step 1: Check for contract pricing (highest priority)
        var contractPrice = await GetContractPrice(customerId, productId, quantity, currentDate);
        if (contractPrice != null)
        {
            return contractPrice;
        }

        // Step 2: Check if customer belongs to a group
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.IsActive);

        if (customer == null)
        {
            throw new InvalidOperationException($"Customer {customerId} not found or inactive");
        }

        if (customer.CustomerGroupId.HasValue)
        {
            // Customer is in a group - compare group tier vs product tier
            var groupTierPrice = await GetGroupTierPrice(customer.CustomerGroupId.Value, productId, quantity);
            var productTierPrice = await GetProductTierPrice(productId, quantity);

            // Return the LOWER price between group tier and product tier
            if (groupTierPrice != null && productTierPrice != null)
            {
                return groupTierPrice.UnitPrice <= productTierPrice.UnitPrice
                    ? groupTierPrice
                    : productTierPrice;
            }

            if (groupTierPrice != null)
            {
                return groupTierPrice;
            }

            if (productTierPrice != null)
            {
                return productTierPrice;
            }
        }
        else
        {
            // Step 3: No group - check product tier pricing
            var productTierPrice = await GetProductTierPrice(productId, quantity);
            if (productTierPrice != null)
            {
                return productTierPrice;
            }
        }

        // Step 4: Fallback to base price
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);

        if (product == null)
        {
            throw new InvalidOperationException($"Product {productId} not found or inactive");
        }

        return new PricingResult
        {
            UnitPrice = product.BasePrice,
            Source = PricingSource.BASE,
            ReferenceId = product.ProductId,
            SourceDescription = "Base Price"
        };
    }

    private async Task<PricingResult?> GetContractPrice(Guid customerId, Guid productId, int quantity, DateTime currentDate)
    {
        var contract = await _context.CustomerContractPricings
            .AsNoTracking()
            .Where(c => c.CustomerId == customerId
                && c.ProductId == productId
                && c.IsActive
                && c.EffectiveFrom <= currentDate
                && (c.EffectiveTo == null || c.EffectiveTo >= currentDate)
                && (c.MinQuantity == null || quantity >= c.MinQuantity)
                && (c.MaxQuantity == null || quantity <= c.MaxQuantity))
            .OrderByDescending(c => c.EffectiveFrom)
            .ThenBy(c => c.UnitPrice)
            .FirstOrDefaultAsync();

        if (contract == null)
        {
            return null;
        }

        return new PricingResult
        {
            UnitPrice = contract.UnitPrice,
            Source = PricingSource.CONTRACT,
            ReferenceId = contract.CustomerContractPricingId,
            SourceDescription = $"Contract {contract.ContractNumber}"
        };
    }

    private async Task<PricingResult?> GetGroupTierPrice(Guid customerGroupId, Guid productId, int quantity)
    {
        var groupTier = await _context.CustomerGroupPricings
            .AsNoTracking()
            .Where(g => g.CustomerGroupId == customerGroupId
                && g.ProductId == productId
                && g.IsActive
                && g.MinQuantity <= quantity
                && (g.MaxQuantity == null || g.MaxQuantity >= quantity))
            .OrderBy(g => g.UnitPrice)
            .FirstOrDefaultAsync();

        if (groupTier == null)
        {
            return null;
        }

        return new PricingResult
        {
            UnitPrice = groupTier.UnitPrice,
            Source = PricingSource.GROUP_TIER,
            ReferenceId = groupTier.CustomerGroupPricingId,
            SourceDescription = "Customer Group Tier Pricing"
        };
    }

    private async Task<PricingResult?> GetProductTierPrice(Guid productId, int quantity)
    {
        var productTier = await _context.ProductTierPricings
            .AsNoTracking()
            .Where(p => p.ProductId == productId
                && p.IsActive
                && p.MinQuantity <= quantity
                && (p.MaxQuantity == null || p.MaxQuantity >= quantity))
            .OrderBy(p => p.UnitPrice)
            .FirstOrDefaultAsync();

        if (productTier == null)
        {
            return null;
        }

        return new PricingResult
        {
            UnitPrice = productTier.UnitPrice,
            Source = PricingSource.PRODUCT_TIER,
            ReferenceId = productTier.ProductTierPricingId,
            SourceDescription = "Product Tier Pricing"
        };
    }
}
