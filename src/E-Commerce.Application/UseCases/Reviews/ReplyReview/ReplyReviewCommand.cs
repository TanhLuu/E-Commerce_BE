using MediatR;

namespace E_Commerce.Application.UseCases.Reviews.ReplyReview;

public record ReplyReviewCommand(
    Guid ReviewId,
    Guid AdminId,
    string ReplyContent
) : IRequest;
