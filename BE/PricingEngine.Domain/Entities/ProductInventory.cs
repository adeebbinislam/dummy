namespace PricingEngine.Domain.Entities;

public class ProductInventory
{
    public Guid ProductInventoryId { get; set; }
    public Guid ProductId { get; set; }
    public int QuantityOnHand { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public DateTime LastUpdated { get; set; }
    
    public Product Product { get; set; } = null!;
}
