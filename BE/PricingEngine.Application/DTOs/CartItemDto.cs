namespace PricingEngine.Application.DTOs;

public class CartItemDto
{
    public Guid CartItemId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal ResolvedUnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string PriceSource { get; set; } = string.Empty;
    public DateTime AddedAt { get; set; }
}

public class AddToCartDto
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartSummaryDto
{
    public Guid CustomerId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public int TotalItems { get; set; }
}
