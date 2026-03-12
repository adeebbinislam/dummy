using PricingEngine.Application.DTOs;
using PricingEngine.Application.Interfaces;
using PricingEngine.Domain.Repositories;

namespace PricingEngine.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
    {
        var customers = await _customerRepository.GetAllAsync();
        return customers.Select(c => new CustomerDto
        {
            CustomerId = c.CustomerId,
            CustomerCode = c.CustomerCode,
            CompanyName = c.CompanyName,
            Email = c.Email,
            Phone = c.Phone,
            CustomerGroupId = c.CustomerGroupId,
            CustomerGroupName = c.CustomerGroup?.GroupName,
            IsActive = c.IsActive
        });
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(Guid customerId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null)
        {
            return null;
        }

        return new CustomerDto
        {
            CustomerId = customer.CustomerId,
            CustomerCode = customer.CustomerCode,
            CompanyName = customer.CompanyName,
            Email = customer.Email,
            Phone = customer.Phone,
            CustomerGroupId = customer.CustomerGroupId,
            CustomerGroupName = customer.CustomerGroup?.GroupName,
            IsActive = customer.IsActive
        };
    }
}
