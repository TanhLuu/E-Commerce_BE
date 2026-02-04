using MediatR;
using E_Commerce.Application.Models.Chat.ViewClosed;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.ViewClosedConversations;

public class ViewClosedConversationsHandler
    : IRequestHandler<
        ViewClosedConversationsQuery,
        IEnumerable<ViewClosedConversationResponse>>
{
    private readonly IConversationRepository _conversationRepository;

    public ViewClosedConversationsHandler(
        IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<IEnumerable<ViewClosedConversationResponse>> Handle(
        ViewClosedConversationsQuery request,
        CancellationToken cancellationToken)
    {
        IEnumerable<Domain.Entities.Conversation> conversations;

        switch (request.Role)
        {
            case "Customer":
                conversations =
                    await _conversationRepository
                        .GetClosedByCustomerAsync(request.RequestUserId);
                break;

            case "Staff":
            case "Admin":
                conversations =
                    await _conversationRepository
                        .GetClosedByStaffAsync(request.RequestUserId);
                break;

            default:
                throw new UnauthorizedAccessException();
        }

        return conversations.Select(x => new ViewClosedConversationResponse
        {
            ConversationId = x.Id,
            CustomerId = x.CustomerId,
            AssignedStaffId = x.AssignedStaffId,
            CreatedAt = x.CreatedAt,
            ClosedAt = x.ClosedAt!.Value
        });
    }
}
