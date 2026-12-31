namespace E_Commerce.Application.Models.Chat.SendMessage;

public class SendStaffMessageResponse
{
    public Guid MessageId { get; set; }
    public Guid ConversationId { get; set; }
    public DateTime SentAt { get; set; }
}
