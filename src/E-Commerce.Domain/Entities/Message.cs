namespace E_Commerce.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string SenderRole { get; set; } = null!;
    public string Content { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Customer { get; set; } = null!;
}
