namespace E_Commerce.Application.Models.Chat.CloseConversation;

public class CloseConversationResponse
{
    public Guid ConversationId { get; set; }
    public DateTime ClosedAt { get; set; }
}
