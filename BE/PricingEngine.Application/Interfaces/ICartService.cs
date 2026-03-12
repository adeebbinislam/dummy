using PricingEngine.Application.DTOs;

namespace PricingEngine.Application.Interfaces;

public interface ICartService
{
    Task<CartItemDto> AddToCartAsync(AddToCartDto request);
    Task<CartSummaryDto> GetCartAsync(Guid customerId);
    Task UpdateCartItemQuantityAsync(Guid cartItemId, int newQuantity);
    Task RemoveFromCartAsync(Guid cartItemId);
    Task ClearCartAsync(Guid customerId);
}
