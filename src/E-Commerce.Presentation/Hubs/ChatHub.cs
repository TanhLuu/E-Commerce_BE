using MediatR;
using Microsoft.AspNetCore.SignalR;
using E_Commerce.Application.Services;
using E_Commerce.Application.UseCases.Chat.AssignConversation;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Presentation.Hubs;

public class ChatHub : Hub
{
    private readonly OnlineUserTracker _onlineTracker;
    private readonly IServiceProvider _serviceProvider;

    public ChatHub(
        OnlineUserTracker onlineTracker,
        IServiceProvider serviceProvider)
    {
        _onlineTracker = onlineTracker;
        _serviceProvider = serviceProvider;
    }

    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"[SignalR] Connected: {Context.UserIdentifier}");

        var userIdStr = Context.UserIdentifier;

        if (!string.IsNullOrWhiteSpace(userIdStr)
            && Guid.TryParse(userIdStr, out var userId))
        {
            _onlineTracker.UserConnected(userId, Context.ConnectionId);

            // ✅ CHỈ staff/admin mới trigger assign
            if (Context.User?.IsInRole("Staff") == true
                || Context.User?.IsInRole("Admin") == true)
            {
                await AssignUnassignedConversations();
            }
        }

        await base.OnConnectedAsync();
    }


    private async Task AssignUnassignedConversations()
    {
        using var scope = _serviceProvider.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var conversationRepo =
            scope.ServiceProvider.GetRequiredService<IConversationRepository>();

        var unassigned =
            await conversationRepo.GetUnassignedWaitingAsync();

        foreach (var convo in unassigned)
        {
            await mediator.Send(new AssignConversationCommand
            {
                ConversationId = convo.Id
            });
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userIdStr = Context.UserIdentifier;

        if (!string.IsNullOrWhiteSpace(userIdStr)
            && Guid.TryParse(userIdStr, out var userId))
        {
            _onlineTracker.UserDisconnected(userId, Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public Task JoinConversation(Guid conversationId)
        => Groups.AddToGroupAsync(Context.ConnectionId, conversationId.ToString());

    public Task LeaveConversation(Guid conversationId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId.ToString());
}
