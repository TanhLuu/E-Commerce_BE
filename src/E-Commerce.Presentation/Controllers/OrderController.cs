using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

using E_Commerce.Application.UseCases.Orders.Admin.ViewOrderDetail;
using E_Commerce.Application.UseCases.Orders.Admin.ViewAllOrders;
using E_Commerce.Application.UseCases.Orders.Admin.UpdateOrderStatus;
using E_Commerce.Application.UseCases.Orders.Customer.CompleteOrder;
using E_Commerce.Application.UseCases.Orders.ViewOrders;
using E_Commerce.Application.UseCases.Orders.ViewOrderDetail;
using E_Commerce.Application.UseCases.Orders.Checkout;
using E_Commerce.Application.UseCases.Orders.CancelOrder;
using E_Commerce.Domain.Enums;
using E_Commerce.Application.Models.Orders.Checkout;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IOrderRepository _orderRepository;

    public OrderController(
        IMediator mediator,
        IOrderRepository orderRepository)
    {
        _mediator = mediator;
        _orderRepository = orderRepository;
    }

    // =====================================================
    // ================= CUSTOMER ==========================
    // =====================================================

    /// <summary>
    /// Checkout cart → create order
    /// </summary>
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var orderId = await _mediator.Send(
            new CheckoutCommand(customerId, request));

        return Ok(new { orderId });
    }

    /// <summary>
    /// Get orders of current customer
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        return Ok(await _mediator.Send(
            new ViewOrdersQuery(customerId)));
    }

    /// <summary>
    /// Get order detail (customer)
    /// </summary>
    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetOrderDetail(Guid orderId)
    {
        return Ok(await _mediator.Send(
            new ViewOrderDetailQuery(orderId)));
    }

    /// <summary>
    /// Complete order (after delivered)
    /// </summary>
    [HttpPost("{orderId:guid}/complete")]
    public async Task<IActionResult> CompleteOrder(Guid orderId)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        await _mediator.Send(
            new CompleteOrderCommand(orderId, customerId));

        return Ok();
    }

    /// <summary>
    /// ❌ CUSTOMER cancel order (ownership required)
    /// </summary>
    [HttpPost("{orderId:guid}/cancel")]
    public async Task<IActionResult> CancelOrderByCustomer(Guid orderId)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null || order.CustomerId != customerId)
            return NotFound();

        await _mediator.Send(
            new CancelOrderCommand(orderId));

        return Ok();
    }

    // =====================================================
    // ================= ADMIN / STAFF =====================
    // =====================================================

    /// <summary>
    /// Admin/Staff view all orders
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        return Ok(await _mediator.Send(
            new ViewAllOrdersQuery()));
    }

    /// <summary>
    /// Admin/Staff view order detail (items + payments + customer)
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpGet("admin/{orderId:guid}")]
    public async Task<IActionResult> GetOrderDetailForAdmin(Guid orderId)
    {
        return Ok(await _mediator.Send(
            new AdminViewOrderDetailQuery(orderId)));
    }

    /// <summary>
    /// Admin/Staff update order status
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{orderId:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        Guid orderId,
        [FromBody] OrderStatus status)
    {
        await _mediator.Send(
            new UpdateOrderStatusCommand(orderId, status));

        return Ok();
    }

    /// <summary>
    /// ❌ ADMIN / STAFF cancel order (no ownership check)
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpPost("admin/{orderId:guid}/cancel")]
    public async Task<IActionResult> CancelOrderByAdmin(Guid orderId)
    {
        await _mediator.Send(
            new CancelOrderCommand(orderId));

        return Ok();
    }
}
