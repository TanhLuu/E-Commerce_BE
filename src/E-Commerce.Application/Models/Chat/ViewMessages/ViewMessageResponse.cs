namespace E_Commerce.Application.Models.Chat.ViewMessages;

public class ViewMessageResponse
{
    public Guid MessageId { get; set; }
    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }
    public string SenderRole { get; set; } = null!;

    public string Content { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
