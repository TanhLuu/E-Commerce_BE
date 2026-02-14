using MediatR;
using E_Commerce.Application.Models.Reviews.Common;

namespace E_Commerce.Application.UseCases.Reviews.GetMyReviewByOrderItem;

public record GetMyReviewByOrderItemQuery(
    Guid CustomerId,
    Guid OrderItemId
) : IRequest<ReviewDetailResponse?>;
