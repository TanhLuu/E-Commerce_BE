using MediatR;

namespace E_Commerce.Application.UseCases.Chat.MarkRead;

public class MarkConversationReadCommand : IRequest<Unit>
{
    public Guid ConversationId { get; set; }
    public Guid ReaderId { get; set; }
    public string Role { get; set; } = null!;
}
