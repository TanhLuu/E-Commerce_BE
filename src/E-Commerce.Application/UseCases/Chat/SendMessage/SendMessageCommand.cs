using E_Commerce.Application.Models.Chat.SendMessage;
using MediatR;

public class SendMessageCommand : IRequest<SendMessageResponse>
{
    public Guid CustomerId { get; set; }
    public string Content { get; set; } = null!;

    // 🔥 ORDER GẮN VÀO CONVERSATION
    public Guid? OrderId { get; set; }
}
