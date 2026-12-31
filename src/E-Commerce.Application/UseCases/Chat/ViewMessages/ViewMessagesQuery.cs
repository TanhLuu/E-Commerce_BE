using MediatR;
using E_Commerce.Application.Models.Chat.ViewMessages;

namespace E_Commerce.Application.UseCases.Chat.ViewMessages;

public class ViewMessagesQuery
    : IRequest<IEnumerable<ViewMessageResponse>>
{
    public Guid ConversationId { get; set; }
    public Guid RequestUserId { get; set; }
    public string Role { get; set; } = null!;
}
