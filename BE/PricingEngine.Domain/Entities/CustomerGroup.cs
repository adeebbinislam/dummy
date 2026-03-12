namespace PricingEngine.Domain.Entities;

public class CustomerGroup
{
    public Guid CustomerGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
