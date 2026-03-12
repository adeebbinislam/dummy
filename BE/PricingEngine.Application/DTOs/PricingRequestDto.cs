namespace PricingEngine.Application.DTOs;

public class PricingRequestDto
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
