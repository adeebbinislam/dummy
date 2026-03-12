using Microsoft.EntityFrameworkCore;
using PricingEngine.Domain.Entities;
using PricingEngine.Domain.Repositories;
using PricingEngine.Infrastructure.Persistence;

namespace PricingEngine.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly PricingDbContext _context;

    public CustomerRepository(PricingDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(Guid customerId)
    {
        return await _context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerGroup)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerGroup)
            .Where(c => c.IsActive)
            .ToListAsync();
    }

    public async Task<Customer?> GetByCustomerCodeAsync(string customerCode)
    {
        return await _context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerGroup)
            .FirstOrDefaultAsync(c => c.CustomerCode == customerCode && c.IsActive);
    }
}
