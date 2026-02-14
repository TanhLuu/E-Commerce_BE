namespace E_Commerce.Application.Models.Reviews.Common;

public class ReviewResponse
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = null!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public string? AdminReply { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RepliedAt { get; set; }
}
