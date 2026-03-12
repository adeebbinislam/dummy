namespace PricingEngine.Domain.Entities;

public class Customer
{
    public Guid CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public Guid? CustomerGroupId { get; set; }
    public bool IsActive { get; set; } = true;
    
    public CustomerGroup? CustomerGroup { get; set; }
}
