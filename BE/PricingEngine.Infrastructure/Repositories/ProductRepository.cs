using Microsoft.EntityFrameworkCore;
using PricingEngine.Domain.Entities;
using PricingEngine.Domain.Repositories;
using PricingEngine.Infrastructure.Persistence;

namespace PricingEngine.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly PricingDbContext _context;

    public ProductRepository(PricingDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(Guid productId)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync();
    }

    public async Task<Product?> GetBySKUAsync(string sku)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.SKU == sku && p.IsActive);
    }
}
