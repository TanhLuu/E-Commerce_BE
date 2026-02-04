using MediatR;
using E_Commerce.Application.Models.Chat.CloseConversation;

namespace E_Commerce.Application.UseCases.Chat.CloseConversation;

public class CloseConversationCommand
    : IRequest<CloseConversationResponse>
{
    public Guid ConversationId { get; set; }
    public Guid RequestUserId { get; set; }
    public string Role { get; set; } = null!;
}
