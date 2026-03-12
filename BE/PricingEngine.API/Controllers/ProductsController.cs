using Microsoft.AspNetCore.Mvc;
using PricingEngine.Application.Interfaces;

namespace PricingEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductResponse>>> GetProducts()
    {
        var products = await _productService.GetAllProductsAsync();

        var response = products.Select(p => new ProductResponse
        {
            ProductId = p.ProductId,
            SKU = p.SKU,
            Name = p.Name,
            Description = p.Description,
            BasePrice = p.BasePrice
        }).ToList();

        return Ok(response);
    }
}

public class ProductResponse
{
    public Guid ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
}
