using PricingEngine.Application.DTOs;

namespace PricingEngine.Application.Interfaces;

public interface IPricingService
{
    Task<PricingResultDto> ResolvePriceAsync(PricingRequestDto request);
}
