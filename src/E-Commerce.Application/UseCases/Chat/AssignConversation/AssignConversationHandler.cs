using MediatR;
using E_Commerce.Application.Interfaces;
using E_Commerce.Application.Models.Chat.Assignment;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Chat.AssignConversation;

public class AssignConversationHandler
    : IRequestHandler<AssignConversationCommand, AssignStaffResult>
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IOnlineStaffProvider _onlineStaffProvider;
    private readonly IConversationRealtimeNotifier _realtimeNotifier;

    public AssignConversationHandler(
        IConversationRepository conversationRepository,
        IOnlineStaffProvider onlineStaffProvider,
        IConversationRealtimeNotifier realtimeNotifier)
    {
        _conversationRepository = conversationRepository;
        _onlineStaffProvider = onlineStaffProvider;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<AssignStaffResult> Handle(
        AssignConversationCommand request,
        CancellationToken cancellationToken)
    {
        var conversation =
            await _conversationRepository.GetByIdAsync(request.ConversationId);

        if (conversation == null)
            throw new KeyNotFoundException("Conversation not found.");

        if (conversation.AssignedStaffId.HasValue)
            return new AssignStaffResult { StaffId = conversation.AssignedStaffId };

        var onlineStaffIds =
            await _onlineStaffProvider.GetOnlineStaffAndAdminIdsAsync();

        Guid? selectedStaffId = null;
        var minLoad = int.MaxValue;

        foreach (var staffId in onlineStaffIds)
        {
            var count =
                await _conversationRepository.CountOpenByStaffAsync(staffId);

            if (count < minLoad)
            {
                minLoad = count;
                selectedStaffId = staffId;
            }
        }

        if (selectedStaffId == null)
            return new AssignStaffResult();

        conversation.AssignedStaffId = selectedStaffId;
        conversation.Status = ConversationStatus.Open;
        conversation.AssignedAt = DateTime.UtcNow;

        await _conversationRepository.UpdateAsync(conversation);
        await _conversationRepository.SaveChangesAsync();

        // 🔔 REALTIME ASSIGN
        await _realtimeNotifier.NotifyConversationAssignedAsync(
            conversation.Id,
            selectedStaffId.Value);

        return new AssignStaffResult
        {
            StaffId = selectedStaffId
        };
    }
}
