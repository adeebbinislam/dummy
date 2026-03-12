using Microsoft.EntityFrameworkCore;
using PricingEngine.Domain.Entities;
using PricingEngine.Domain.Repositories;
using PricingEngine.Infrastructure.Persistence;

namespace PricingEngine.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly PricingDbContext _context;

    public CartRepository(PricingDbContext context)
    {
        _context = context;
    }

    public async Task<CartItem?> GetByIdAsync(Guid cartItemId)
    {
        return await _context.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.CartItemId == cartItemId);
    }

    public async Task<IEnumerable<CartItem>> GetCartItemsByCustomerIdAsync(Guid customerId)
    {
        return await _context.CartItems
            .AsNoTracking()
            .Include(c => c.Product)
            .Where(c => c.CustomerId == customerId)
            .OrderBy(c => c.AddedAt)
            .ToListAsync();
    }

    public async Task<CartItem?> GetCartItemAsync(Guid customerId, Guid productId)
    {
        return await _context.CartItems
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.ProductId == productId);
    }

    public async Task AddAsync(CartItem cartItem)
    {
        await _context.CartItems.AddAsync(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CartItem cartItem)
    {
        _context.CartItems.Update(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);
        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ClearCartAsync(Guid customerId)
    {
        var cartItems = await _context.CartItems
            .Where(c => c.CustomerId == customerId)
            .ToListAsync();

        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();
    }
}
