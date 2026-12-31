using MediatR;
using E_Commerce.Application.Models.Chat.ViewConversation;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.ViewAssignedConversations;

public class ViewAssignedConversationsHandler
    : IRequestHandler<
        ViewAssignedConversationsQuery,
        IEnumerable<ViewConversationResponse>>
{
    private readonly IConversationRepository _conversationRepository;

    public ViewAssignedConversationsHandler(
        IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<IEnumerable<ViewConversationResponse>> Handle(
        ViewAssignedConversationsQuery request,
        CancellationToken cancellationToken)
    {
        var conversations =
            await _conversationRepository.GetStaffInboxAsync(request.StaffId);

        return conversations.Select(x => new ViewConversationResponse
        {
            ConversationId = x.Id,
            CustomerId = x.CustomerId,
            AssignedStaffId = x.AssignedStaffId,
            Status = x.Status.ToString(),
            CreatedAt = x.CreatedAt,
            AssignedAt = x.AssignedAt
        });
    }
}
