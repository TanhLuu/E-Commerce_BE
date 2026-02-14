using MediatR;

namespace E_Commerce.Application.UseCases.Reviews.DeleteReview;

public record DeleteReviewCommand(
    Guid ReviewId
) : IRequest;
