using PricingEngine.Application.DTOs;

namespace PricingEngine.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(Guid productId);
}
