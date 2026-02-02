using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

using E_Commerce.Application.UseCases.Payments.ViewPayments;
using E_Commerce.Application.UseCases.Payments.ViewPaymentDetail;
using E_Commerce.Application.UseCases.Payments.Admin.ViewAllPayments;
using E_Commerce.Application.UseCases.Payments.CreatePayOSPayment;
using E_Commerce.Application.UseCases.Payments.Customer.CancelPayment;
using E_Commerce.Application.UseCases.Payments.Customer.ReturnPayment;
using E_Commerce.Application.UseCases.Payments.LookupPayment;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // =====================================================
    // ================= CUSTOMER ==========================
    // =====================================================

    /// <summary>
    /// Get all payments of current customer
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMyPayments()
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        return Ok(await _mediator.Send(
            new ViewPaymentsQuery(customerId)));
    }

    /// <summary>
    /// Get payment detail (customer only)
    /// </summary>
    [HttpGet("{paymentId:guid}")]
    public async Task<IActionResult> GetPaymentDetail(Guid paymentId)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        return Ok(await _mediator.Send(
            new ViewPaymentDetailQuery(paymentId, customerId)));
    }

    // =====================================================
    // ================= LOOKUP (PAYOS RETURN / CANCEL) ====
    // =====================================================

    /// <summary>
    /// Lookup payment by orderCode (PayOS return / cancel)
    /// </summary>
    [HttpGet("lookup/{orderCode:long}")]
    public async Task<IActionResult> LookupPayment(long orderCode)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        return Ok(await _mediator.Send(
            new LookupPaymentQuery(orderCode, customerId)));
    }

    // =====================================================
    // ================= ADMIN / STAFF =====================
    // =====================================================

    /// <summary>
    /// Admin/Staff view all payments
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetAllPayments()
    {
        return Ok(await _mediator.Send(
            new ViewAllPaymentsQuery()));
    }

    // =====================================================
    // ================= PAYOS =============================
    // =====================================================

    /// <summary>
    /// Create PayOS payment for an order
    /// </summary>
    [HttpPost("payos/{orderId:guid}")]
    public async Task<IActionResult> CreatePayOSPayment(Guid orderId)
    {
        return Ok(await _mediator.Send(
            new CreatePayOSPaymentCommand(orderId)));
    }

    // =====================================================
    // ================= CALLBACK FROM UI ==================
    // =====================================================

    /// <summary>
    /// User cancelled payment on PayOS page
    /// </summary>
    [HttpPost("{orderId:guid}/cancel")]
    public async Task<IActionResult> CancelPayment(Guid orderId)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        await _mediator.Send(
            new CancelPaymentCommand(orderId, customerId));

        return Ok();
    }

    /// <summary>
    /// User returned from PayOS (success page)
    /// </summary>
    [HttpPost("{orderId:guid}/return")]
    public async Task<IActionResult> ReturnPayment(Guid orderId)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        await _mediator.Send(
            new ReturnPaymentCommand(orderId, customerId));

        return Ok();
    }
}
