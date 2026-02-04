using MediatR;
using E_Commerce.Application.Models.Chat.ViewConversation;

namespace E_Commerce.Application.UseCases.Chat.ViewAssignedConversations;

public class ViewAssignedConversationsQuery
    : IRequest<IEnumerable<ViewConversationResponse>>
{
    public Guid StaffId { get; set; }
}
