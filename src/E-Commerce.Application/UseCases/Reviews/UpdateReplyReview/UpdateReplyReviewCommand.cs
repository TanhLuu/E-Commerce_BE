using MediatR;

namespace E_Commerce.Application.UseCases.Reviews.UpdateReplyReview;

public record UpdateReplyReviewCommand(
    Guid ReviewId,
    Guid AdminId,
    string ReplyContent
) : IRequest;
