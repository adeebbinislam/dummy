namespace PricingEngine.Domain.Entities;

public class ProductTierPricing
{
    public Guid ProductTierPricingId { get; set; }
    public Guid ProductId { get; set; }
    public int MinQuantity { get; set; }
    public int? MaxQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
    
    public Product Product { get; set; } = null!;
}
