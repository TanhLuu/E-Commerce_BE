using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.MarkRead;

public class MarkConversationReadHandler
    : IRequestHandler<MarkConversationReadCommand, Unit>
{
    private readonly IConversationRepository _conversationRepo;
    private readonly IMessageRepository _messageRepo;

    public MarkConversationReadHandler(
        IConversationRepository conversationRepo,
        IMessageRepository messageRepo)
    {
        _conversationRepo = conversationRepo;
        _messageRepo = messageRepo;
    }

    public async Task<Unit> Handle(
        MarkConversationReadCommand request,
        CancellationToken cancellationToken)
    {
        var conversation =
            await _conversationRepo.GetByIdAsync(request.ConversationId);

        if (conversation == null)
            throw new KeyNotFoundException("Conversation not found");

        // 🔐 CHECK QUYỀN
        if (request.Role == "Customer"
            && conversation.CustomerId != request.ReaderId)
            throw new UnauthorizedAccessException();

        if ((request.Role == "Staff" || request.Role == "Admin")
            && conversation.AssignedStaffId != request.ReaderId)
            throw new UnauthorizedAccessException();

        await _messageRepo.MarkAsReadAsync(
            request.ConversationId,
            request.ReaderId);

        await _messageRepo.SaveChangesAsync();

        return Unit.Value;
    }
}
