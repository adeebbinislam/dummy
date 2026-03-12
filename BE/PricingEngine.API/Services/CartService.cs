using Microsoft.EntityFrameworkCore;
using PricingEngine.API.Data;
using PricingEngine.API.Domain.Entities;

namespace PricingEngine.API.Services;

public class CartService : ICartService
{
    private readonly PricingDbContext _context;
    private readonly IPricingService _pricingService;

    public CartService(PricingDbContext context, IPricingService pricingService)
    {
        _context = context;
        _pricingService = pricingService;
    }

    public async Task<CartItem> AddToCart(Guid customerId, Guid productId, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));
        }

        // Resolve pricing using PricingService
        var pricingResult = await _pricingService.ResolvePrice(customerId, productId, quantity);

        // Check if item already exists in cart
        var existingCartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.ProductId == productId);

        if (existingCartItem != null)
        {
            // Update existing cart item with new quantity and re-resolve pricing
            existingCartItem.Quantity = quantity;
            existingCartItem.ResolvedUnitPrice = pricingResult.UnitPrice;
            existingCartItem.LineTotal = pricingResult.UnitPrice * quantity;
            existingCartItem.PriceSource = pricingResult.Source.ToString();
            existingCartItem.PricingReferenceId = pricingResult.ReferenceId;
            existingCartItem.AddedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingCartItem;
        }

        // Create new cart item with pricing snapshot
        var cartItem = new CartItem
        {
            CartItemId = Guid.NewGuid(),
            CustomerId = customerId,
            ProductId = productId,
            Quantity = quantity,
            ResolvedUnitPrice = pricingResult.UnitPrice,
            LineTotal = pricingResult.UnitPrice * quantity,
            PriceSource = pricingResult.Source.ToString(),
            PricingReferenceId = pricingResult.ReferenceId,
            AddedAt = DateTime.UtcNow
        };

        _context.CartItems.Add(cartItem);
        await _context.SaveChangesAsync();

        return cartItem;
    }

    public async Task<List<CartItem>> GetCartItems(Guid customerId)
    {
        return await _context.CartItems
            .Include(c => c.Product)
            .Include(c => c.Customer)
            .Where(c => c.CustomerId == customerId)
            .OrderByDescending(c => c.AddedAt)
            .ToListAsync();
    }

    public async Task<bool> RemoveFromCart(Guid cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);
        
        if (cartItem == null)
        {
            return false;
        }

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> UpdateQuantity(Guid cartItemId, int newQuantity)
    {
        if (newQuantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(newQuantity));
        }

        var cartItem = await _context.CartItems.FindAsync(cartItemId);
        
        if (cartItem == null)
        {
            return false;
        }

        // Re-resolve pricing with new quantity
        var pricingResult = await _pricingService.ResolvePrice(
            cartItem.CustomerId, 
            cartItem.ProductId, 
            newQuantity);

        // Update cart item with new pricing snapshot
        cartItem.Quantity = newQuantity;
        cartItem.ResolvedUnitPrice = pricingResult.UnitPrice;
        cartItem.LineTotal = pricingResult.UnitPrice * newQuantity;
        cartItem.PriceSource = pricingResult.Source.ToString();
        cartItem.PricingReferenceId = pricingResult.ReferenceId;
        cartItem.AddedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<decimal> GetCartTotal(Guid customerId)
    {
        return await _context.CartItems
            .Where(c => c.CustomerId == customerId)
            .SumAsync(c => c.LineTotal);
    }
}
