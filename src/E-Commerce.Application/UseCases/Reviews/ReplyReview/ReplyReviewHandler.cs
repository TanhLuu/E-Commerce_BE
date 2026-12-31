using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Reviews.ReplyReview;

public class ReplyReviewHandler
    : IRequestHandler<ReplyReviewCommand>
{
    private readonly IReviewRepository _reviewRepo;

    public ReplyReviewHandler(IReviewRepository reviewRepo)
    {
        _reviewRepo = reviewRepo;
    }

    public async Task Handle(
        ReplyReviewCommand request,
        CancellationToken ct)
    {
        // 1️⃣ Validate content
        if (string.IsNullOrWhiteSpace(request.ReplyContent))
            throw new BadRequestException("Reply content cannot be empty");

        // 2️⃣ Get review (Tracking version)
        var review = await _reviewRepo
            .GetByIdForUpdateAsync(request.ReviewId);

        if (review == null)
            throw new NotFoundException("Review not found");

        // 3️⃣ Prevent double reply
        if (!string.IsNullOrWhiteSpace(review.AdminReply))
            throw new ConflictException("This review has already been replied");

        // 4️⃣ Update fields
        review.AdminReply = request.ReplyContent;
        review.RepliedByAdminId = request.AdminId;
        review.RepliedAt = DateTime.UtcNow;

        await _reviewRepo.SaveChangesAsync();
    }
}
