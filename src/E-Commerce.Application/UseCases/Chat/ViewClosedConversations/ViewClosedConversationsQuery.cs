using MediatR;
using E_Commerce.Application.Models.Chat.ViewClosed;

namespace E_Commerce.Application.UseCases.Chat.ViewClosedConversations;

public class ViewClosedConversationsQuery
    : IRequest<IEnumerable<ViewClosedConversationResponse>>
{
    public Guid RequestUserId { get; set; }
    public string Role { get; set; } = null!;
}
