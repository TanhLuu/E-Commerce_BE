using E_Commerce.Application.Models.Chat.ViewMessages;

namespace E_Commerce.Application.Models.Chat.ViewHistory;

public class ViewConversationHistoryResponse
{
    public Guid ConversationId { get; set; }
    public Guid? AssignedStaffId { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public List<ViewMessageResponse> Messages { get; set; } = new();
}
