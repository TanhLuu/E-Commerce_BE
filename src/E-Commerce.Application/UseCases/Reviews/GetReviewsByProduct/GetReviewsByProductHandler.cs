using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Reviews.Common;

namespace E_Commerce.Application.UseCases.Reviews.GetReviewsByProduct;

public class GetReviewsByProductHandler
    : IRequestHandler<GetReviewsByProductQuery, IEnumerable<ReviewResponse>>
{
    private readonly IReviewRepository _repo;

    public GetReviewsByProductHandler(IReviewRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<ReviewResponse>> Handle(
        GetReviewsByProductQuery request,
        CancellationToken ct)
    {
        var reviews = await _repo
            .GetByProductIdAsync(request.ProductId);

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
