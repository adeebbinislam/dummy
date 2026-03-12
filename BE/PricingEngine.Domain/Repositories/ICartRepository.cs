using PricingEngine.Domain.Entities;

namespace PricingEngine.Domain.Repositories;

public interface ICartRepository
{
    Task<CartItem?> GetByIdAsync(Guid cartItemId);
    Task<IEnumerable<CartItem>> GetCartItemsByCustomerIdAsync(Guid customerId);
    Task<CartItem?> GetCartItemAsync(Guid customerId, Guid productId);
    Task AddAsync(CartItem cartItem);
    Task UpdateAsync(CartItem cartItem);
    Task RemoveAsync(Guid cartItemId);
    Task ClearCartAsync(Guid customerId);
}
