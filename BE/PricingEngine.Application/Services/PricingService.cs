using PricingEngine.Application.DTOs;
using PricingEngine.Application.Interfaces;
using PricingEngine.Domain.Repositories;

namespace PricingEngine.Application.Services;

public class PricingService : IPricingService
{
    private readonly IPricingRepository _pricingRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;

    public PricingService(
        IPricingRepository pricingRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository)
    {
        _pricingRepository = pricingRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
    }

    public async Task<PricingResultDto> ResolvePriceAsync(PricingRequestDto request)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero", nameof(request.Quantity));
        }

        var currentDate = DateTime.UtcNow;

        var contractPrice = await GetContractPriceAsync(request.CustomerId, request.ProductId, request.Quantity, currentDate);
        if (contractPrice != null)
        {
            return contractPrice;
        }

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
        if (customer == null || !customer.IsActive)
        {
            throw new InvalidOperationException($"Customer {request.CustomerId} not found or inactive");
        }

        if (customer.CustomerGroupId.HasValue)
        {
            var groupTierPrice = await GetGroupTierPriceAsync(customer.CustomerGroupId.Value, request.ProductId, request.Quantity);
            var productTierPrice = await GetProductTierPriceAsync(request.ProductId, request.Quantity);

            if (groupTierPrice != null && productTierPrice != null)
            {
                return groupTierPrice.UnitPrice <= productTierPrice.UnitPrice
                    ? groupTierPrice
                    : productTierPrice;
            }

            if (groupTierPrice != null)
            {
                return groupTierPrice;
            }

            if (productTierPrice != null)
            {
                return productTierPrice;
            }
        }
        else
        {
            var productTierPrice = await GetProductTierPriceAsync(request.ProductId, request.Quantity);
            if (productTierPrice != null)
            {
                return productTierPrice;
            }
        }

        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null || !product.IsActive)
        {
            throw new InvalidOperationException($"Product {request.ProductId} not found or inactive");
        }

        return new PricingResultDto
        {
            UnitPrice = product.BasePrice,
            Source = PricingSource.BASE.ToString(),
            ReferenceId = product.ProductId,
            SourceDescription = "Base Price"
        };
    }

    private async Task<PricingResultDto?> GetContractPriceAsync(Guid customerId, Guid productId, int quantity, DateTime currentDate)
    {
        var contract = await _pricingRepository.GetContractPricingAsync(customerId, productId, quantity, currentDate);
        if (contract == null)
        {
            return null;
        }

        return new PricingResultDto
        {
            UnitPrice = contract.UnitPrice,
            Source = PricingSource.CONTRACT.ToString(),
            ReferenceId = contract.CustomerContractPricingId,
            SourceDescription = $"Contract {contract.ContractNumber}"
        };
    }

    private async Task<PricingResultDto?> GetGroupTierPriceAsync(Guid customerGroupId, Guid productId, int quantity)
    {
        var groupTier = await _pricingRepository.GetGroupTierPricingAsync(customerGroupId, productId, quantity);
        if (groupTier == null)
        {
            return null;
        }

        return new PricingResultDto
        {
            UnitPrice = groupTier.UnitPrice,
            Source = PricingSource.GROUP_TIER.ToString(),
            ReferenceId = groupTier.CustomerGroupPricingId,
            SourceDescription = "Customer Group Tier Pricing"
        };
    }

    private async Task<PricingResultDto?> GetProductTierPriceAsync(Guid productId, int quantity)
    {
        var productTier = await _pricingRepository.GetProductTierPricingAsync(productId, quantity);
        if (productTier == null)
        {
            return null;
        }

        return new PricingResultDto
        {
            UnitPrice = productTier.UnitPrice,
            Source = PricingSource.PRODUCT_TIER.ToString(),
            ReferenceId = productTier.ProductTierPricingId,
            SourceDescription = "Product Tier Pricing"
        };
    }
}
