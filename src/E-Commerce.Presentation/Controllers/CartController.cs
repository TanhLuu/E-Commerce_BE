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
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token"));

        var result = await _mediator.Send(
            new ViewCartQuery(customerId));

        return Ok(result);
    }

    // =========================
    // ADD TO CART
    // =========================
    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(AddToCartCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }

    // =========================
    // UPDATE QUANTITY
    // =========================
    [HttpPut("items")]
    public async Task<IActionResult> UpdateCartItem(UpdateCartItemCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }

    // =========================
    // REMOVE ITEM
    // =========================
    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveCartItem(Guid cartItemId)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token"));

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
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token"));

        await _mediator.Send(
            new UpdateCartItemSelectionCommand(
                customerId,
                cartItemId,
                isSelected));

        return Ok();
    }
}
