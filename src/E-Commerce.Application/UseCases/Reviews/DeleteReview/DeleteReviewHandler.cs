using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Reviews.DeleteReview;

public class DeleteReviewHandler
    : IRequestHandler<DeleteReviewCommand>
{
    private readonly IReviewRepository _reviewRepo;

    public DeleteReviewHandler(IReviewRepository reviewRepo)
    {
        _reviewRepo = reviewRepo;
    }

    public async Task Handle(
        DeleteReviewCommand request,
        CancellationToken ct)
    {
        // 1️⃣ Lấy review (tracking)
        var review = await _reviewRepo
            .GetByIdForUpdateAsync(request.ReviewId);

        if (review == null)
            throw new NotFoundException("Review not found");

        // 2️⃣ Remove
        _reviewRepo.Remove(review);

        // 3️⃣ Save
        await _reviewRepo.SaveChangesAsync();
    }
}
