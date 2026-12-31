using System.Security.Claims;
using E_Commerce.Application.Services;
using E_Commerce.Application.UseCases.Chat.AssignConversation;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace E_Commerce.Presentation.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly OnlineUserTracker _onlineTracker;
    private readonly IConversationRepository _conversations;
    private readonly IMediator _mediator;
    private readonly ILogger<ChatHub> _logger;

    public ChatHub(
        OnlineUserTracker onlineTracker,
        IConversationRepository conversations,
        IMediator mediator,
        ILogger<ChatHub> logger)
    {
        _onlineTracker = onlineTracker;
        _conversations = conversations;
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogDebug("Chat client connected: {UserId}", Context.UserIdentifier);

        _onlineTracker.UserConnected(GetUserId(), Context.ConnectionId);

        // Conversations opened while nobody was online are waiting for a staff member.
        if (Context.User!.IsInRole("Staff") || Context.User.IsInRole("Admin"))
            await AssignUnassignedConversationsAsync();

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _onlineTracker.UserDisconnected(GetUserId(), Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinConversation(Guid conversationId)
    {
        var conversation = await _conversations.GetByIdAsync(conversationId);

        // One message for both cases, so the hub does not reveal which ids exist.
        if (conversation is null ||
            !conversation.CanBeReadBy(GetUserId(), Context.User!.FindFirstValue("role")))
            throw new HubException("Conversation not found");

        await Groups.AddToGroupAsync(Context.ConnectionId, conversationId.ToString());
    }

    public Task LeaveConversation(Guid conversationId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId.ToString());

    private async Task AssignUnassignedConversationsAsync()
    {
        foreach (var conversation in await _conversations.GetUnassignedWaitingAsync())
        {
            await _mediator.Send(new AssignConversationCommand
            {
                ConversationId = conversation.Id
            });
        }
    }

    private Guid GetUserId() => Guid.Parse(Context.UserIdentifier!);
}
