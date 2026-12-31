using MediatR;
using E_Commerce.Application.Models.Chat.ViewMessages;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.ViewMessages;

public class ViewMessagesHandler
    : IRequestHandler<ViewMessagesQuery, IEnumerable<ViewMessageResponse>>
{
    private readonly IMessageRepository _messageRepository;
    private readonly IConversationRepository _conversationRepository;

    public ViewMessagesHandler(
        IMessageRepository messageRepository,
        IConversationRepository conversationRepository)
    {
        _messageRepository = messageRepository;
        _conversationRepository = conversationRepository;
    }

    public async Task<IEnumerable<ViewMessageResponse>> Handle(
        ViewMessagesQuery request,
        CancellationToken cancellationToken)
    {
        var conversation =
            await _conversationRepository.GetByIdAsync(request.ConversationId);

        if (conversation == null)
            throw new NotFoundException("Conversation not found.");

        if (!conversation.CanBeReadBy(request.RequestUserId, request.Role))
            throw new ForbiddenException();

        var messages =
            await _messageRepository.GetByConversationAsync(
                request.ConversationId);

        return messages.Select(x => new ViewMessageResponse
        {
            MessageId = x.Id,
            ConversationId = x.ConversationId,
            SenderId = x.SenderId,
            SenderRole = x.SenderRole,
            Content = x.Content,
            CreatedAt = x.CreatedAt
        });
    }
}
