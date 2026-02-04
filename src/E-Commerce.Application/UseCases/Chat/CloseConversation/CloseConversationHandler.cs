using MediatR;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Models.Chat.CloseConversation;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.CloseConversation;

public class CloseConversationHandler
    : IRequestHandler<CloseConversationCommand, CloseConversationResponse>
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IConversationRealtimeNotifier _realtimeNotifier;

    public CloseConversationHandler(
        IConversationRepository conversationRepository,
        IConversationRealtimeNotifier realtimeNotifier)
    {
        _conversationRepository = conversationRepository;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<CloseConversationResponse> Handle(
        CloseConversationCommand request,
        CancellationToken cancellationToken)
    {
        var conversation =
            await _conversationRepository.GetByIdAsync(request.ConversationId);

        if (conversation == null)
            throw new KeyNotFoundException("Conversation not found.");

        if (conversation.Status == ConversationStatus.Closed)
            throw new InvalidOperationException("Conversation already closed.");

        // 🔐 AUTH
        if (request.Role == "Customer"
            && conversation.CustomerId != request.RequestUserId)
            throw new UnauthorizedAccessException();

        if ((request.Role == "Staff" || request.Role == "Admin")
            && conversation.AssignedStaffId != request.RequestUserId)
            throw new UnauthorizedAccessException();

        // 🔥 UPDATE DB
        conversation.Status = ConversationStatus.Closed;
        conversation.ClosedAt = DateTime.UtcNow;

        await _conversationRepository.UpdateAsync(conversation);
        await _conversationRepository.SaveChangesAsync();

        // 🔔 REALTIME
        await _realtimeNotifier.NotifyConversationClosedAsync(
            conversation.Id,
            request.RequestUserId,
            request.Role,
            conversation.ClosedAt.Value);

        return new CloseConversationResponse
        {
            ConversationId = conversation.Id,
            ClosedAt = conversation.ClosedAt.Value
        };
    }
}
