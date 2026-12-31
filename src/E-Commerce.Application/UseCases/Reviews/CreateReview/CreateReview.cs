using MediatR;

namespace E_Commerce.Application.UseCases.Reviews.CreateReview;

public record CreateReviewCommand(
    Guid CustomerId,
    Guid OrderItemId,
    int Rating,
    string? Comment
) : IRequest;
