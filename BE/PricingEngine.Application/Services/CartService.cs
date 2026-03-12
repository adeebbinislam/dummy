using PricingEngine.Application.DTOs;
using PricingEngine.Application.Interfaces;
using PricingEngine.Domain.Entities;
using PricingEngine.Domain.Repositories;

namespace PricingEngine.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IPricingService _pricingService;
    private readonly IProductRepository _productRepository;

    public CartService(
        ICartRepository cartRepository,
        IPricingService pricingService,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _pricingService = pricingService;
        _productRepository = productRepository;
    }

    public async Task<CartItemDto> AddToCartAsync(AddToCartDto request)
    {
        var pricingRequest = new PricingRequestDto
        {
            CustomerId = request.CustomerId,
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

        var pricingResult = await _pricingService.ResolvePriceAsync(pricingRequest);
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product == null)
        {
            throw new InvalidOperationException($"Product {request.ProductId} not found");
        }

        var existingCartItem = await _cartRepository.GetCartItemAsync(request.CustomerId, request.ProductId);

        if (existingCartItem != null)
        {
            existingCartItem.Quantity = request.Quantity;
            existingCartItem.ResolvedUnitPrice = pricingResult.UnitPrice;
            existingCartItem.LineTotal = pricingResult.UnitPrice * request.Quantity;
            existingCartItem.PriceSource = pricingResult.Source;
            existingCartItem.PricingReferenceId = pricingResult.ReferenceId;

            await _cartRepository.UpdateAsync(existingCartItem);

            return MapToDto(existingCartItem, product);
        }

        var cartItem = new CartItem
        {
            CartItemId = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            ResolvedUnitPrice = pricingResult.UnitPrice,
            LineTotal = pricingResult.UnitPrice * request.Quantity,
            PriceSource = pricingResult.Source,
            PricingReferenceId = pricingResult.ReferenceId,
            AddedAt = DateTime.UtcNow
        };

        await _cartRepository.AddAsync(cartItem);

        return MapToDto(cartItem, product);
    }

    public async Task<CartSummaryDto> GetCartAsync(Guid customerId)
    {
        var cartItems = await _cartRepository.GetCartItemsByCustomerIdAsync(customerId);
        var items = new List<CartItemDto>();

        foreach (var item in cartItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                items.Add(MapToDto(item, product));
            }
        }

        return new CartSummaryDto
        {
            CustomerId = customerId,
            Items = items,
            TotalAmount = items.Sum(i => i.LineTotal),
            TotalItems = items.Count
        };
    }

    public async Task UpdateCartItemQuantityAsync(Guid cartItemId, int newQuantity)
    {
        if (newQuantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(newQuantity));
        }

        var cartItem = await _cartRepository.GetByIdAsync(cartItemId);

        if (cartItem == null)
        {
            throw new InvalidOperationException($"Cart item {cartItemId} not found");
        }

        var pricingRequest = new PricingRequestDto
        {
            CustomerId = cartItem.CustomerId,
            ProductId = cartItem.ProductId,
            Quantity = newQuantity
        };

        var pricingResult = await _pricingService.ResolvePriceAsync(pricingRequest);

        cartItem.Quantity = newQuantity;
        cartItem.ResolvedUnitPrice = pricingResult.UnitPrice;
        cartItem.LineTotal = pricingResult.UnitPrice * newQuantity;
        cartItem.PriceSource = pricingResult.Source;
        cartItem.PricingReferenceId = pricingResult.ReferenceId;

        await _cartRepository.UpdateAsync(cartItem);
    }

    public async Task RemoveFromCartAsync(Guid cartItemId)
    {
        await _cartRepository.RemoveAsync(cartItemId);
    }

    public async Task ClearCartAsync(Guid customerId)
    {
        await _cartRepository.ClearCartAsync(customerId);
    }

    private static CartItemDto MapToDto(CartItem cartItem, Domain.Entities.Product product)
    {
        return new CartItemDto
        {
            CartItemId = cartItem.CartItemId,
            CustomerId = cartItem.CustomerId,
            ProductId = cartItem.ProductId,
            ProductName = product.Name,
            ProductSKU = product.SKU,
            Quantity = cartItem.Quantity,
            ResolvedUnitPrice = cartItem.ResolvedUnitPrice,
            LineTotal = cartItem.LineTotal,
            PriceSource = cartItem.PriceSource,
            AddedAt = cartItem.AddedAt
        };
    }
}
