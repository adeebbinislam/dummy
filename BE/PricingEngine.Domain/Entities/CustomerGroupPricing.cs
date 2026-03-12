namespace PricingEngine.Domain.Entities;

public class CustomerGroupPricing
{
    public Guid CustomerGroupPricingId { get; set; }
    public Guid CustomerGroupId { get; set; }
    public Guid ProductId { get; set; }
    public int MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
    
    public CustomerGroup CustomerGroup { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
