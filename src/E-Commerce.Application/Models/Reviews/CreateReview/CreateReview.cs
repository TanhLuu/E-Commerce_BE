namespace E_Commerce.Application.Models.Reviews.CreateReview;

public class CreateReviewRequest
{
    public Guid OrderItemId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
}
