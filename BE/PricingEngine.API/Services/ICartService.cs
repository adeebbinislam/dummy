using PricingEngine.API.Domain.Entities;

namespace PricingEngine.API.Services;

public interface ICartService
{
    Task<CartItem> AddToCart(Guid customerId, Guid productId, int quantity);
    Task<List<CartItem>> GetCartItems(Guid customerId);
    Task<bool> RemoveFromCart(Guid cartItemId);
    Task<bool> UpdateQuantity(Guid cartItemId, int newQuantity);
    Task<decimal> GetCartTotal(Guid customerId);
}
