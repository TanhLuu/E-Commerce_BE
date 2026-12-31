using MediatR;
using E_Commerce.Application.Models.Chat.ViewStaffConversations;

namespace E_Commerce.Application.UseCases.Chat.ViewMyAssignedConversations;

public class ViewMyAssignedConversationsQuery
    : IRequest<IEnumerable<ViewStaffConversationResponse>>
{
    public Guid StaffId { get; set; }
}
