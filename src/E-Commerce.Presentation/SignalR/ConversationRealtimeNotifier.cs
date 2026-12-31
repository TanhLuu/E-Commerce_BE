using E_Commerce.Application.Interfaces;
using E_Commerce.Presentation.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace E_Commerce.Presentation.SignalR;

public class ConversationRealtimeNotifier
    : IConversationRealtimeNotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public ConversationRealtimeNotifier(
        IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyMessagesReadAsync(
        Guid conversationId,
        Guid readerId)
    {
        await _hubContext.Clients
            .Group(conversationId.ToString())
            .SendAsync("MessagesRead", new
            {
                ConversationId = conversationId,
                ReaderId = readerId
            });
    }

    public async Task NotifyConversationClosedAsync(
        Guid conversationId,
        Guid closedByUserId,
        string role,
        DateTime closedAt)
    {
        await _hubContext.Clients
            .Group(conversationId.ToString())
            .SendAsync("ConversationClosed", new
            {
                ConversationId = conversationId,
                ClosedByUserId = closedByUserId,
                Role = role,
                ClosedAt = closedAt
            });
    }

    public async Task NotifyConversationAssignedAsync(
        Guid conversationId,
        Guid staffId)
    {
        await _hubContext.Clients
            .Group(conversationId.ToString())
            .SendAsync("ConversationAssigned", new
            {
                ConversationId = conversationId,
                StaffId = staffId
            });
    }
}
