namespace PricingEngine.Domain.Entities;

public class CartItem
{
    public Guid CartItemId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal ResolvedUnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string PriceSource { get; set; } = string.Empty;
    public Guid? PricingReferenceId { get; set; }
    public DateTime AddedAt { get; set; }
    
    public Customer Customer { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
