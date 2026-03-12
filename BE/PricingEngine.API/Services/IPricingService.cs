namespace PricingEngine.API.Services;

public interface IPricingService
{
    Task<PricingResult> ResolvePrice(Guid customerId, Guid productId, int quantity);
}

public class PricingResult
{
    public decimal UnitPrice { get; set; }
    public PricingSource Source { get; set; }
    public Guid? ReferenceId { get; set; }
    public string SourceDescription { get; set; } = string.Empty;
}

public enum PricingSource
{
    CONTRACT,
    GROUP_TIER,
    PRODUCT_TIER,
    BASE
}
