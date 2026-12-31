namespace E_Commerce.Application.Models.Reviews.Common;

public class ReviewDetailResponse
{
    public Guid Id { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid ProductId { get; set; }

    public int Rating { get; set; }
    public string? Comment { get; set; }

    public string? AdminReply { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? RepliedAt { get; set; }
}
