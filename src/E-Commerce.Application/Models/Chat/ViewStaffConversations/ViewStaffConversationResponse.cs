namespace E_Commerce.Application.Models.Chat.ViewStaffConversations;

public class ViewStaffConversationResponse
{
    public Guid ConversationId { get; set; }
    public Guid CustomerId { get; set; }

    public string Status { get; set; } = null!;
    public DateTime? AssignedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
