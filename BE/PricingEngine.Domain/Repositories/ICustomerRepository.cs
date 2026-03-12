using PricingEngine.Domain.Entities;

namespace PricingEngine.Domain.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid customerId);
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByCustomerCodeAsync(string customerCode);
}
