using Microsoft.AspNetCore.SignalR;
using E_Commerce.Application.Interfaces;
using E_Commerce.Presentation.Hubs;

namespace E_Commerce.Presentation.SignalR;

public class ChatRealtimeNotifier : IChatRealtimeNotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatRealtimeNotifier(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyConversationAsync(
        Guid conversationId,
        object payload)
    {
        await _hubContext.Clients
            .Group(conversationId.ToString())
            .SendAsync("ReceiveMessage", payload);
    }
}
