using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Reviews.Common;

namespace E_Commerce.Application.UseCases.Reviews.GetReviewsForAdmin;

public class GetReviewsForAdminHandler
    : IRequestHandler<GetReviewsForAdminQuery, IEnumerable<ReviewResponse>>
{
    private readonly IReviewRepository _repo;

    public GetReviewsForAdminHandler(IReviewRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<ReviewResponse>> Handle(
        GetReviewsForAdminQuery request,
        CancellationToken ct)
    {
        var reviews = await _repo
            .GetForAdminAsync(request.Replied);

        return reviews.Select(x => new ReviewResponse
        {
            Id = x.Id,
            CustomerName = x.Customer.FullName,
            Rating = x.Rating,
            Comment = x.Comment,
            AdminReply = x.AdminReply,
            CreatedAt = x.CreatedAt,
            RepliedAt = x.RepliedAt
        });
    }
}
