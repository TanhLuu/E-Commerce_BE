namespace E_Commerce.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }
    public string SenderRole { get; set; } = null!; // Customer | Staff | Admin

    public string Content { get; set; } = null!;
    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation
    public Conversation Conversation { get; set; } = null!;
}
