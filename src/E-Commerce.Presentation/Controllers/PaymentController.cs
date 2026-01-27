using MediatR;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Application.UseCases.Payments.CreatePayOSPayment;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create PayOS payment for an order
    /// </summary>
    [HttpPost("payos/{orderId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePayOSPayment(
        [FromRoute] Guid orderId)
    {
        var result = await _mediator.Send(
            new CreatePayOSPaymentCommand(orderId));

        return Ok(result);
    }


}
