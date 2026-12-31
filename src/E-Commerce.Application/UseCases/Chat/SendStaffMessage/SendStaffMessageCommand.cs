using MediatR;
using E_Commerce.Application.Models.Chat.SendMessage;

namespace E_Commerce.Application.UseCases.Chat.SendStaffMessage;

public class SendStaffMessageCommand
    : IRequest<SendStaffMessageResponse>
{
    public Guid StaffId { get; set; }
    public Guid ConversationId { get; set; }
    public string Content { get; set; } = null!;
}
