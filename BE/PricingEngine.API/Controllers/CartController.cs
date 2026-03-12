using Microsoft.AspNetCore.Mvc;
using PricingEngine.Application.Interfaces;
using PricingEngine.Application.DTOs;

namespace PricingEngine.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpPost("add")]
    [ProducesResponseType(typeof(CartItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CartItemResponse>> AddToCart([FromBody] AddToCartRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var addToCartDto = new AddToCartDto
            {
                CustomerId = request.CustomerId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };

            var cartItem = await _cartService.AddToCartAsync(addToCartDto);

            var response = MapToResponse(cartItem);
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

    [HttpGet("{customerId}")]
    [ProducesResponseType(typeof(CartSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CartSummaryResponse>> GetCart(Guid customerId)
    {
        var cartSummary = await _cartService.GetCartAsync(customerId);

        var response = new CartSummaryResponse
        {
            CustomerId = cartSummary.CustomerId,
            Items = cartSummary.Items.Select(MapToResponse).ToList(),
            TotalAmount = cartSummary.TotalAmount,
            ItemCount = cartSummary.TotalItems
        };

        return Ok(response);
    }

    [HttpPut("{cartItemId}/quantity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateQuantity(Guid cartItemId, [FromBody] UpdateQuantityRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _cartService.UpdateCartItemQuantityAsync(cartItemId, request.Quantity);
            return Ok(new { message = "Quantity updated and pricing re-resolved" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{cartItemId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> RemoveFromCart(Guid cartItemId)
    {
        try
        {
            await _cartService.RemoveFromCartAsync(cartItemId);
            return Ok(new { message = "Item removed from cart" });
        }
        catch (InvalidOperationException)
        {
            return NotFound(new { error = "Cart item not found" });
        }
    }

    private CartItemResponse MapToResponse(CartItemDto cartItem)
    {
        return new CartItemResponse
        {
            CartItemId = cartItem.CartItemId,
            CustomerId = cartItem.CustomerId,
            ProductId = cartItem.ProductId,
            ProductName = cartItem.ProductName,
            ProductSKU = cartItem.ProductSKU,
            Quantity = cartItem.Quantity,
            ResolvedUnitPrice = cartItem.ResolvedUnitPrice,
            LineTotal = cartItem.LineTotal,
            PriceSource = cartItem.PriceSource,
            PricingReferenceId = null,
            AddedAt = cartItem.AddedAt
        };
    }
}

public class AddToCartRequest
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateQuantityRequest
{
    public int Quantity { get; set; }
}

public class CartItemResponse
{
    public Guid CartItemId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? ProductSKU { get; set; }
    public int Quantity { get; set; }
    public decimal ResolvedUnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string PriceSource { get; set; } = string.Empty;
    public Guid? PricingReferenceId { get; set; }
    public DateTime AddedAt { get; set; }
}

public class CartSummaryResponse
{
    public Guid CustomerId { get; set; }
    public List<CartItemResponse> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
}
