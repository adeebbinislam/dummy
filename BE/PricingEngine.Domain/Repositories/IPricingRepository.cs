using PricingEngine.Domain.Entities;

namespace PricingEngine.Domain.Repositories;

public interface IPricingRepository
{
    Task<CustomerContractPricing?> GetContractPricingAsync(Guid customerId, Guid productId, int quantity, DateTime currentDate);
    Task<CustomerGroupPricing?> GetGroupTierPricingAsync(Guid customerGroupId, Guid productId, int quantity);
    Task<ProductTierPricing?> GetProductTierPricingAsync(Guid productId, int quantity);
}
