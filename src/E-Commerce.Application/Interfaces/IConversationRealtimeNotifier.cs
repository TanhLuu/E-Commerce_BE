namespace E_Commerce.Application.Interfaces;

public interface IConversationRealtimeNotifier
{
    Task NotifyMessagesReadAsync(Guid conversationId, Guid readerId);

    Task NotifyConversationClosedAsync(
        Guid conversationId,
        Guid closedByUserId,
        string role,
        DateTime closedAt);

    Task NotifyConversationAssignedAsync(
        Guid conversationId,
        Guid staffId);
}
