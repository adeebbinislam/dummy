using Microsoft.AspNetCore.Mvc;
using PricingEngine.Application.Interfaces;
using PricingEngine.Application.DTOs;

namespace PricingEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    private readonly IPricingService _pricingService;

    public PricingController(IPricingService pricingService)
    {
        _pricingService = pricingService;
    }

    [HttpPost("resolve")]
    [ProducesResponseType(typeof(PricingResolveResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingResolveResponse>> ResolvePrice([FromBody] PricingRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var pricingRequest = new PricingRequestDto
            {
                CustomerId = request.CustomerId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            var result = await _pricingService.ResolvePriceAsync(pricingRequest);

            var response = new PricingResolveResponse
            {
                Price = result.UnitPrice,
                Source = result.Source,
                ReferenceId = result.ReferenceId,
                Trace = new PricingTrace
                {
                    CustomerId = request.CustomerId,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    ResolvedPrice = result.UnitPrice,
                    PricingSource = result.Source,
                    SourceDescription = result.SourceDescription,
                    Decision = GetDecisionTrace(result.Source, result.SourceDescription)
                }
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    private string GetDecisionTrace(string source, string description)
    {
        return source switch
        {
            "CONTRACT" => $"✓ Contract pricing found and applied: {description}",
            "GROUP_TIER" => $"✓ Customer group tier pricing applied (lower than product tier): {description}",
            "PRODUCT_TIER" => $"✓ Product tier pricing applied: {description}",
            "BASE" => $"✓ No tier or contract pricing found, using base price: {description}",
            _ => description
        };
    }

    [HttpPost("resolve-batch")]
    [ProducesResponseType(typeof(BatchPricingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BatchPricingResponse>> ResolveBatchPrice([FromBody] BatchPricingRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var results = new List<ItemPricingResult>();
        var errors = new List<string>();

        foreach (var item in request.Items)
        {
            try
            {
                var pricingRequest = new PricingRequestDto
                {
                    CustomerId = request.CustomerId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                };

                var pricingResult = await _pricingService.ResolvePriceAsync(pricingRequest);

                results.Add(new ItemPricingResult
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = pricingResult.UnitPrice,
                    LineTotal = pricingResult.UnitPrice * item.Quantity,
                    Source = pricingResult.Source,
                    ReferenceId = pricingResult.ReferenceId,
                    SourceDescription = pricingResult.SourceDescription
                });
            }
            catch (Exception ex)
            {
                errors.Add($"Product {item.ProductId}: {ex.Message}");
            }
        }

        var response = new BatchPricingResponse
        {
            CustomerId = request.CustomerId,
            Items = results,
            TotalAmount = results.Sum(r => r.LineTotal),
            Errors = errors
        };

        return Ok(response);
    }
}

public class PricingRequest
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class PricingResolveResponse
{
    public decimal Price { get; set; }
    public string Source { get; set; } = string.Empty;
    public Guid? ReferenceId { get; set; }
    public PricingTrace Trace { get; set; } = new();
}

public class PricingTrace
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal ResolvedPrice { get; set; }
    public string PricingSource { get; set; } = string.Empty;
    public string SourceDescription { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty;
}

public class BatchPricingRequest
{
    public Guid CustomerId { get; set; }
    public List<BatchPricingItem> Items { get; set; } = new();
}

public class BatchPricingItem
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class ItemPricingResult
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string Source { get; set; } = string.Empty;
    public Guid? ReferenceId { get; set; }
    public string SourceDescription { get; set; } = string.Empty;
}

public class BatchPricingResponse
{
    public Guid CustomerId { get; set; }
    public List<ItemPricingResult> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public List<string> Errors { get; set; } = new();
}
