using MediatR;
using E_Commerce.Application.Models.Reviews.Common;

namespace E_Commerce.Application.UseCases.Reviews.GetReviewsForAdmin;

public record GetReviewsForAdminQuery(
    bool? Replied
) : IRequest<IEnumerable<ReviewResponse>>;
