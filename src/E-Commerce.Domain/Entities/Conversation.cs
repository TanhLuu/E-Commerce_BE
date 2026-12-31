using E_Commerce.Domain.Enums;

namespace E_Commerce.Domain.Entities;

public class Conversation
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }
    public Guid? AssignedStaffId { get; set; }

    public ConversationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Navigation
    public User Customer { get; set; } = null!;
    public User? AssignedStaff { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
