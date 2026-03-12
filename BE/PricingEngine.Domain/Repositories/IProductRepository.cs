using PricingEngine.Domain.Entities;

namespace PricingEngine.Domain.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid productId);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetBySKUAsync(string sku);
}
