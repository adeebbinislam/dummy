using Microsoft.EntityFrameworkCore;
using PricingEngine.Domain.Entities;
using PricingEngine.Domain.Repositories;
using PricingEngine.Infrastructure.Persistence;

namespace PricingEngine.Infrastructure.Repositories;

public class PricingRepository : IPricingRepository
{
    private readonly PricingDbContext _context;

    public PricingRepository(PricingDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerContractPricing?> GetContractPricingAsync(Guid customerId, Guid productId, int quantity, DateTime currentDate)
    {
        return await _context.CustomerContractPricings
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
    }

    public async Task<CustomerGroupPricing?> GetGroupTierPricingAsync(Guid customerGroupId, Guid productId, int quantity)
    {
        return await _context.CustomerGroupPricings
            .AsNoTracking()
            .Where(g => g.CustomerGroupId == customerGroupId
                && g.ProductId == productId
                && g.IsActive
                && g.MinQuantity <= quantity
                && (g.MaxQuantity == null || g.MaxQuantity >= quantity))
            .OrderBy(g => g.UnitPrice)
            .FirstOrDefaultAsync();
    }

    public async Task<ProductTierPricing?> GetProductTierPricingAsync(Guid productId, int quantity)
    {
        return await _context.ProductTierPricings
            .AsNoTracking()
            .Where(p => p.ProductId == productId
                && p.IsActive
                && p.MinQuantity <= quantity
                && (p.MaxQuantity == null || p.MaxQuantity >= quantity))
            .OrderBy(p => p.UnitPrice)
            .FirstOrDefaultAsync();
    }
}
