using E_Commerce.Application.UseCases.Chat.CloseConversation;
using E_Commerce.Application.UseCases.Chat.MarkRead;
using E_Commerce.Application.UseCases.Chat.SendMessage;
using E_Commerce.Application.UseCases.Chat.SendStaffMessage;
using E_Commerce.Application.UseCases.Chat.ViewAssignedConversations;
using E_Commerce.Application.UseCases.Chat.ViewClosedConversations;
using E_Commerce.Application.UseCases.Chat.ViewCustomerHistory;
using E_Commerce.Application.UseCases.Chat.ViewMessages;
using E_Commerce.Application.UseCases.Chat.ViewMyAssignedConversations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IMediator _mediator;

    public ChatController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // =========================
    // CUSTOMER SEND MESSAGE
    // =========================
    [HttpPost("messages")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> SendMessage(
    [FromBody] SendMessageCommand command)
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        command.CustomerId = customerId;

        var result = await _mediator.Send(command);

        return Ok(result); // ✅ FE nhận được ConversationId
    }


    // =========================
    // STAFF / ADMIN VIEW ASSIGNED CONVERSATIONS
    // =========================
    [HttpGet("assigned")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> GetAssignedConversations()
    {
        var staffId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("UserId not found in token"));

        var result = await _mediator.Send(
            new ViewAssignedConversationsQuery
            {
                StaffId = staffId
            });

        return Ok(result);
    }

    [HttpGet("conversations/{conversationId}/messages")]
    [Authorize]
    public async Task<IActionResult> GetMessages(Guid conversationId)
    {
        var result = await _mediator.Send(
            new ViewMessagesQuery
            {
                ConversationId = conversationId,
                RequestUserId = Guid.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                Role = User.FindFirstValue("role")!
            });

        return Ok(result);
    }

    // =======================================
    // CUSTOMER – VIEW FULL CHAT HISTORY
    // =======================================
    [HttpGet("customer/history")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyChatHistory()
    {
        var customerId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _mediator.Send(
            new ViewCustomerChatHistoryQuery
            {
                CustomerId = customerId
            });

        return Ok(result);
    }

    // =======================================
    // STAFF / ADMIN – VIEW MY CONVERSATIONS
    // =======================================
    [HttpGet("staff/my-conversations")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> GetMyConversations()
    {
        var staffId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _mediator.Send(
            new ViewMyAssignedConversationsQuery
            {
                StaffId = staffId
            });

        return Ok(result);
    }

    // =======================================
    // STAFF / ADMIN SEND MESSAGE
    // =======================================
    [HttpPost("staff/messages")]
    [Authorize(Roles = "Staff,Admin")]
    public async Task<IActionResult> SendStaffMessage(
        [FromBody] SendStaffMessageCommand command)
    {
        var staffId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        command.StaffId = staffId;

        var result = await _mediator.Send(command);

        return Ok(result);
    }

    // =======================================
    // CLOSE CONVERSATION
    // =======================================
    [HttpPost("conversations/{conversationId}/close")]
    [Authorize]
    public async Task<IActionResult> CloseConversation(Guid conversationId)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var role = User.FindFirst("role")!.Value;

        var result = await _mediator.Send(
            new CloseConversationCommand
            {
                ConversationId = conversationId,
                RequestUserId = userId,
                Role = role
            });

        return Ok(result);
    }

    // =======================================
    // VIEW CLOSED CONVERSATIONS
    // =======================================
    [HttpGet("closed")]
    [Authorize]
    public async Task<IActionResult> GetClosedConversations()
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var role = User.FindFirst("role")!.Value;

        var result = await _mediator.Send(
            new ViewClosedConversationsQuery
            {
                RequestUserId = userId,
                Role = role
            });

        return Ok(result);
    }

    // =======================================
    // MARK CONVERSATION AS READ
    // =======================================
    [HttpPost("conversations/{conversationId}/read")]
    [Authorize]
    public async Task<IActionResult> MarkAsRead(Guid conversationId)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var role = User.FindFirst("role")!.Value;

        await _mediator.Send(new MarkConversationReadCommand
        {
            ConversationId = conversationId,
            ReaderId = userId,
            Role = role
        });

        return NoContent();
    }

}
