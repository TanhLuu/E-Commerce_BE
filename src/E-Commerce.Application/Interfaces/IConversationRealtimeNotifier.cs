namespace E_Commerce.Application.Interfaces;

public interface IConversationRealtimeNotifier
{
    Task NotifyConversationClosedAsync(
        Guid conversationId,
        Guid closedByUserId,
        string role,
        DateTime closedAt);

    Task NotifyConversationAssignedAsync(
        Guid conversationId,
        Guid staffId);
}
