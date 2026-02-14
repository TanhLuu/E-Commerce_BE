using MediatR;
using E_Commerce.Application.Models.Reviews.Common;

namespace E_Commerce.Application.UseCases.Reviews.GetReviewsByProduct;

public record GetReviewsByProductQuery(
    Guid ProductId
) : IRequest<IEnumerable<ReviewResponse>>;
