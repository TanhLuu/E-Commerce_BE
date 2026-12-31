namespace E_Commerce.Application.Models.Chat.ViewConversation;

public class ViewConversationResponse
{
    public Guid ConversationId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? AssignedStaffId { get; set; }

    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? AssignedAt { get; set; }
}
