using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Reviews.UpdateReplyReview;

public class UpdateReplyReviewHandler
    : IRequestHandler<UpdateReplyReviewCommand>
{
    private readonly IReviewRepository _reviewRepo;

    public UpdateReplyReviewHandler(IReviewRepository reviewRepo)
    {
        _reviewRepo = reviewRepo;
    }

    public async Task Handle(
        UpdateReplyReviewCommand request,
        CancellationToken ct)
    {
        // 1️⃣ Validate
        if (string.IsNullOrWhiteSpace(request.ReplyContent))
            throw new BadRequestException("Reply content cannot be empty");

        // 2️⃣ Get review (TRACKING)
        var review = await _reviewRepo
            .GetByIdForUpdateAsync(request.ReviewId);

        if (review == null)
            throw new NotFoundException("Review not found");

        // 3️⃣ Check if review has reply
        if (string.IsNullOrWhiteSpace(review.AdminReply))
            throw new ConflictException("This review has not been replied yet");

        // 4️⃣ Update reply
        review.AdminReply = request.ReplyContent;
        review.RepliedByAdminId = request.AdminId;
        review.RepliedAt = DateTime.UtcNow;

        await _reviewRepo.SaveChangesAsync();
    }
}
