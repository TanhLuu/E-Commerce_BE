using MediatR;
using E_Commerce.Application.Models.Chat.ViewHistory;
using E_Commerce.Application.Models.Chat.ViewMessages;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.ViewCustomerHistory;

public class ViewCustomerChatHistoryHandler
    : IRequestHandler<
        ViewCustomerChatHistoryQuery,
        IEnumerable<ViewConversationHistoryResponse>>
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IMessageRepository _messageRepository;

    public ViewCustomerChatHistoryHandler(
        IConversationRepository conversationRepository,
        IMessageRepository messageRepository)
    {
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
    }

    public async Task<IEnumerable<ViewConversationHistoryResponse>> Handle(
        ViewCustomerChatHistoryQuery request,
        CancellationToken cancellationToken)
    {
        // 1️⃣ Lấy tất cả conversation của customer
        var conversations =
            await _conversationRepository.GetCustomerInboxAsync(
                request.CustomerId);

        var result = new List<ViewConversationHistoryResponse>();

        // 2️⃣ Với mỗi conversation → load message
        foreach (var conversation in conversations)
        {
            var messages =
                await _messageRepository.GetByConversationAsync(
                    conversation.Id);

            result.Add(new ViewConversationHistoryResponse
            {
                ConversationId = conversation.Id,
                AssignedStaffId = conversation.AssignedStaffId,
                Status = conversation.Status.ToString(),
                CreatedAt = conversation.CreatedAt,
                Messages = messages.Select(m => new ViewMessageResponse
                {
                    MessageId = m.Id,
                    ConversationId = m.ConversationId,
                    SenderId = m.SenderId,
                    SenderRole = m.SenderRole,
                    Content = m.Content,
                    CreatedAt = m.CreatedAt
                }).ToList()
            });
        }

        return result;
    }
}
