namespace PricingEngine.Application.DTOs;

public class PricingResultDto
{
    public decimal UnitPrice { get; set; }
    public string Source { get; set; } = string.Empty;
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
