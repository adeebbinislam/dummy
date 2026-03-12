using Microsoft.AspNetCore.Mvc;
using PricingEngine.Application.Interfaces;

namespace PricingEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<CustomerResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CustomerResponse>>> GetCustomers()
    {
        var customers = await _customerService.GetAllCustomersAsync();

        var response = customers.Select(c => new CustomerResponse
        {
            CustomerId = c.CustomerId,
            CustomerCode = c.CustomerCode,
            CompanyName = c.CompanyName,
            Email = c.Email,
            Phone = c.Phone,
            CustomerGroupId = c.CustomerGroupId,
            CustomerGroupName = c.CustomerGroupName
        }).ToList();

        return Ok(response);
    }
}

public class CustomerResponse
{
    public Guid CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public Guid? CustomerGroupId { get; set; }
    public string? CustomerGroupName { get; set; }
}
