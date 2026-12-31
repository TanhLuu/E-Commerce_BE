using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using E_Commerce.Application.UseCases.Carts.AddToCart;
using E_Commerce.Application.UseCases.Carts.RemoveCartItem;
using E_Commerce.Application.UseCases.Carts.UpdateCartItem;
using E_Commerce.Application.UseCases.Carts.UpdateCartItemSelection;
using E_Commerce.Application.UseCases.Carts.ViewCart;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // =========================
    // VIEW CART
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetMyCart()
    {
        var customerId = GetCustomerId();

        var result = await _mediator.Send(
            new ViewCartQuery(customerId));

        return Ok(result);
    }

    // =========================
    // ADD TO CART
    // =========================
    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(AddToCartRequest request)
    {
        await _mediator.Send(new AddToCartCommand(
            GetCustomerId(), request.ProductId, request.Quantity));
        return Ok();
    }

    // =========================
    // UPDATE QUANTITY
    // =========================
    [HttpPut("items")]
    public async Task<IActionResult> UpdateCartItem(UpdateCartItemRequest request)
    {
        await _mediator.Send(new UpdateCartItemCommand(
            GetCustomerId(), request.CartItemId, request.Quantity));
        return Ok();
    }

    // =========================
    // REMOVE ITEM
    // =========================
    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveCartItem(Guid cartItemId)
    {
        var customerId = GetCustomerId();

        await _mediator.Send(
            new RemoveCartItemCommand(customerId, cartItemId));

        return Ok();
    }

    // =========================
    // SELECT / UNSELECT ITEM
    // =========================
    [HttpPatch("items/{cartItemId}/select")]
    public async Task<IActionResult> UpdateSelection(
        Guid cartItemId,
        [FromQuery] bool isSelected)
    {
        var customerId = GetCustomerId();

        await _mediator.Send(
            new UpdateCartItemSelectionCommand(
                customerId,
                cartItemId,
                isSelected));

        return Ok();
    }

    private Guid GetCustomerId()
        => Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token"));
}
