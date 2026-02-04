using MediatR;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.UseCases.Chat.AssignConversation;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.Services;

public class ChatService
{
    private readonly IConversationRepository _conversationRepo;
    private readonly IMessageRepository _messageRepo;
    private readonly IChatRealtimeNotifier _realtimeNotifier;
    private readonly IMediator _mediator;

    public ChatService(
        IConversationRepository conversationRepo,
        IMessageRepository messageRepo,
        IChatRealtimeNotifier realtimeNotifier,
        IMediator mediator)
    {
        _conversationRepo = conversationRepo;
        _messageRepo = messageRepo;
        _realtimeNotifier = realtimeNotifier;
        _mediator = mediator;
    }

    public async Task<Guid> SendCustomerMessageAsync(
    Guid customerId,
    string content)
    {
        var conversation =
            await _conversationRepo.GetOpenByCustomerAsync(customerId);

        if (conversation == null)
        {
            conversation = new Conversation
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Status = ConversationStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            await _conversationRepo.AddAsync(conversation);
            await _conversationRepo.SaveChangesAsync();
        }

        // 🔥🔥🔥 FIX QUAN TRỌNG NHẤT
        // Có conversation nhưng CHƯA assign → assign ngay
        if (conversation.AssignedStaffId == null)
        {
            await _mediator.Send(new AssignConversationCommand
            {
                ConversationId = conversation.Id
            });
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            SenderId = customerId,
            SenderRole = "Customer",
            Content = content,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _messageRepo.AddAsync(message);
        await _messageRepo.SaveChangesAsync();

        await _realtimeNotifier.NotifyConversationAsync(
            conversation.Id,
            new
            {
                MessageId = message.Id,
                ConversationId = conversation.Id,
                SenderId = message.SenderId,
                SenderRole = message.SenderRole,
                Content = message.Content,
                CreatedAt = message.CreatedAt
            });

        return conversation.Id;
    }

}
