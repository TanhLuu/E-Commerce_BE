using MediatR;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.MarkRead;

public class MarkConversationReadHandler
    : IRequestHandler<MarkConversationReadCommand, Unit>
{
    private readonly IConversationRepository _conversationRepo;
    private readonly IMessageRepository _messageRepo;
    private readonly IConversationRealtimeNotifier _notifier;

    public MarkConversationReadHandler(
        IConversationRepository conversationRepo,
        IMessageRepository messageRepo,
        IConversationRealtimeNotifier notifier)
    {
        _conversationRepo = conversationRepo;
        _messageRepo = messageRepo;
        _notifier = notifier;
    }

    public async Task<Unit> Handle(
        MarkConversationReadCommand request,
        CancellationToken cancellationToken)
    {
        var conversation =
            await _conversationRepo.GetByIdAsync(request.ConversationId);

        if (conversation == null)
            throw new NotFoundException("Conversation not found");

        // 🔐 CHECK QUYỀN
        if (request.Role == "Customer"
            && conversation.CustomerId != request.ReaderId)
            throw new ForbiddenException();

        if ((request.Role == "Staff" || request.Role == "Admin")
            && conversation.AssignedStaffId != request.ReaderId)
            throw new ForbiddenException();

        await _messageRepo.MarkAsReadAsync(
            request.ConversationId,
            request.ReaderId);

        await _messageRepo.SaveChangesAsync();

        await _notifier.NotifyMessagesReadAsync(
            request.ConversationId,
            request.ReaderId);

        return Unit.Value;
    }
}
