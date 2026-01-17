using E_Commerce.Application.Models.Orders.Checkout;
using E_Commerce.Application.UseCases.Orders.CancelOrder;
using E_Commerce.Application.UseCases.Orders.Checkout;
using E_Commerce.Application.UseCases.Orders.ViewOrderDetail;
using E_Commerce.Application.UseCases.Orders.ViewOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token")
        );

        var orderId = await _mediator.Send(
            new CheckoutCommand(customerId, request));

        return Ok(new { orderId });
    }

    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token")
        );

        var result = await _mediator.Send(
            new ViewOrdersQuery(customerId));

        return Ok(result);
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderDetail(Guid orderId)
    {
        var result = await _mediator.Send(
            new ViewOrderDetailQuery(orderId));

        return Ok(result);
    }

    [HttpPost("{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid orderId)
    {
        await _mediator.Send(
            new CancelOrderCommand(orderId));

        return Ok();
    }
}
