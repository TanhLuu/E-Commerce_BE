using MediatR;
using E_Commerce.Application.Models.Chat.ViewStaffConversations;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.ViewMyAssignedConversations;

public class ViewMyAssignedConversationsHandler
    : IRequestHandler<
        ViewMyAssignedConversationsQuery,
        IEnumerable<ViewStaffConversationResponse>>
{
    private readonly IConversationRepository _conversationRepository;

    public ViewMyAssignedConversationsHandler(
        IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<IEnumerable<ViewStaffConversationResponse>> Handle(
        ViewMyAssignedConversationsQuery request,
        CancellationToken cancellationToken)
    {
        var conversations =
            await _conversationRepository.GetStaffInboxAsync(
                request.StaffId);

        return conversations.Select(x => new ViewStaffConversationResponse
        {
            ConversationId = x.Id,
            CustomerId = x.CustomerId,
            Status = x.Status.ToString(),
            AssignedAt = x.AssignedAt,
            CreatedAt = x.CreatedAt
        });
    }
}
