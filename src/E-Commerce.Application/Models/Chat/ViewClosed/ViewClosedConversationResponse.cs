namespace E_Commerce.Application.Models.Chat.ViewClosed;

public class ViewClosedConversationResponse
{
    public Guid ConversationId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? AssignedStaffId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime ClosedAt { get; set; }
}
