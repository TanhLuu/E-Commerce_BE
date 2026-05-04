using MediatR;
using E_Commerce.Application.Models.Chat.Assignment;

namespace E_Commerce.Application.UseCases.Chat.AssignConversation;

public class AssignConversationCommand
    : IRequest<AssignStaffResult>
{
    public Guid ConversationId { get; set; }
}



