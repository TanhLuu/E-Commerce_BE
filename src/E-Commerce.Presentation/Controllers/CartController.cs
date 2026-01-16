
using E_Commerce.Application.UseCases.Carts.AddToCart;
using E_Commerce.Application.UseCases.Carts.RemoveCartItem;
using E_Commerce.Application.UseCases.Carts.UpdateCartItem;
using E_Commerce.Application.UseCases.Carts.ViewCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

    [HttpGet]
    public async Task<IActionResult> GetMyCart()
    {
        var customerId = Guid.Parse(User.FindFirst("id")!.Value);
        var result = await _mediator.Send(
            new ViewCartQuery(customerId));

        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(AddToCartCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }

    [HttpPut("items")]
    public async Task<IActionResult> UpdateCartItem(UpdateCartItemCommand command)
    {
        await _mediator.Send(command);
        return Ok();
    }

    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveCartItem(Guid cartItemId)
    {
        var customerId = Guid.Parse(User.FindFirst("id")!.Value);

        await _mediator.Send(
            new RemoveCartItemCommand(customerId, cartItemId));

        return Ok();
    }
}
