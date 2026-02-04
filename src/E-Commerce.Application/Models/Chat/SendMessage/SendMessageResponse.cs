namespace E_Commerce.Application.Models.Chat.SendMessage;

public class SendMessageResponse
{
    public Guid ConversationId { get; set; }
    public DateTime SentAt { get; set; }
}
