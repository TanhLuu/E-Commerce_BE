using E_Commerce.Application.Models.Chat.SendMessage;
using E_Commerce.Application.Services;
using MediatR;

namespace E_Commerce.Application.UseCases.Chat.SendMessage;

public class SendMessageHandler
    : IRequestHandler<SendMessageCommand, SendMessageResponse>
{
    private readonly ChatService _chatService;

    public SendMessageHandler(ChatService chatService)
    {
        _chatService = chatService;
    }

    public async Task<SendMessageResponse> Handle(
        SendMessageCommand request,
        CancellationToken cancellationToken)
    {
        var conversationId =
            await _chatService.SendCustomerMessageAsync(
                request.CustomerId,
                request.Content);

        return new SendMessageResponse
        {
            ConversationId = conversationId,
            SentAt = DateTime.UtcNow
        };
    }
}

