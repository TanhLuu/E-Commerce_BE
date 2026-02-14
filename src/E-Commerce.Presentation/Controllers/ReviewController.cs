using E_Commerce.Application.Models.Reviews.CreateReview;
using E_Commerce.Application.Models.Reviews.ReplyReview;
using E_Commerce.Application.UseCases.Reviews.CreateReview;
using E_Commerce.Application.UseCases.Reviews.GetMyReviewByOrderItem;
using E_Commerce.Application.UseCases.Reviews.GetReviewsByProduct;
using E_Commerce.Application.UseCases.Reviews.GetReviewsForAdmin;
using E_Commerce.Application.UseCases.Reviews.ReplyReview;
using E_Commerce.Application.UseCases.Reviews.UpdateReplyReview;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Application.Models.Reviews.UpdateReplyReview;
using E_Commerce.Application.UseCases.Reviews.DeleteReview;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ================= CREATE REVIEW =================

    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateReviewRequest request)
    {
        var customerId = Guid.Parse(
            User.FindFirst("sub")!.Value);

        await _mediator.Send(
            new CreateReviewCommand(
                customerId,
                request.OrderItemId,
                request.Rating,
                request.Comment));

        return StatusCode(StatusCodes.Status201Created);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost("{id}/reply")]
    public async Task<IActionResult> Reply(
        Guid id,
        [FromBody] ReplyReviewRequest request)
    {
        var adminId = Guid.Parse(
            User.FindFirst("sub")!.Value);

        await _mediator.Send(
            new ReplyReviewCommand(
                id,
                adminId,
                request.ReplyContent));

        return NoContent();
    }

    // ================= PUBLIC =================

    [AllowAnonymous]
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var result = await _mediator.Send(
            new GetReviewsByProductQuery(productId));

        return Ok(result);
    }

    // ================= ADMIN VIEW =================

    [Authorize(Roles = "Admin,Staff")]
    [HttpGet("admin")]
    public async Task<IActionResult> GetForAdmin(
        [FromQuery] bool? replied)
    {
        var result = await _mediator.Send(
            new GetReviewsForAdminQuery(replied));

        return Ok(result);
    }

    // ================= CUSTOMER VIEW OWN REVIEW =================

    [Authorize(Roles = "Customer")]
    [HttpGet("my/order-item/{orderItemId}")]
    public async Task<IActionResult> GetMyReview(
        Guid orderItemId)
    {
        var customerId = Guid.Parse(
            User.FindFirst("sub")!.Value);

        var result = await _mediator.Send(
            new GetMyReviewByOrderItemQuery(
                customerId,
                orderItemId));

        if (result == null)
            return NotFound("You have not reviewed this item yet");

        return Ok(result);
    }

    // ================= UPDATE REPLY =================

    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id}/reply")]
    public async Task<IActionResult> UpdateReply(
        Guid id,
        [FromBody] UpdateReplyReviewRequest request)
    {
        var adminId = Guid.Parse(
            User.FindFirst("sub")!.Value);

        await _mediator.Send(
            new UpdateReplyReviewCommand(
                id,
                adminId,
                request.ReplyContent));

        return NoContent();
    }

    // ================= HARD DELETE =================

    [Authorize(Roles = "Admin,Staff")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(
            new DeleteReviewCommand(id));

        return NoContent();
    }


}
