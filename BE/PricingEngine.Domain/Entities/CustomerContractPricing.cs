namespace PricingEngine.Domain.Entities;

public class CustomerContractPricing
{
    public Guid CustomerContractPricingId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int? MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
    
    public Customer Customer { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
