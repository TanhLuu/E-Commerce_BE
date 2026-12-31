namespace E_Commerce.Application.Interfaces;

public interface IChatRealtimeNotifier
{
    Task NotifyConversationAsync(
        Guid conversationId,
        object message);
}
