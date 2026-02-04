using MediatR;
using E_Commerce.Application.Models.Chat.SendMessage;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.SendStaffMessage;

public class SendStaffMessageHandler
    : IRequestHandler<SendStaffMessageCommand, SendStaffMessageResponse>
{
    private readonly IConversationRepository _conversationRepo;
    private readonly IMessageRepository _messageRepo;
    private readonly IChatRealtimeNotifier _realtimeNotifier;

    public SendStaffMessageHandler(
        IConversationRepository conversationRepo,
        IMessageRepository messageRepo,
        IChatRealtimeNotifier realtimeNotifier)
    {
        _conversationRepo = conversationRepo;
        _messageRepo = messageRepo;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<SendStaffMessageResponse> Handle(
        SendStaffMessageCommand request,
        CancellationToken cancellationToken)
    {
        // 1️⃣ Conversation tồn tại?
        var conversation =
            await _conversationRepo.GetByIdAsync(request.ConversationId);

        if (conversation == null)
            throw new KeyNotFoundException("Conversation not found.");

        // 2️⃣ Conversation có thuộc staff/admin này không?
        if (conversation.AssignedStaffId != request.StaffId)
            throw new UnauthorizedAccessException(
                "You are not assigned to this conversation.");

        // 3️⃣ Conversation còn Open?
        if (conversation.Status == ConversationStatus.Closed)
            throw new InvalidOperationException(
                "Conversation is closed.");

        // 4️⃣ Tạo message
        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            SenderId = request.StaffId,
            SenderRole = "Staff",
            Content = request.Content,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _messageRepo.AddAsync(message);
        await _messageRepo.SaveChangesAsync();

        // 5️⃣ Push realtime cho customer + staff đang mở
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

        return new SendStaffMessageResponse
        {
            MessageId = message.Id,
            ConversationId = conversation.Id,
            SentAt = message.CreatedAt
        };
    }
}
