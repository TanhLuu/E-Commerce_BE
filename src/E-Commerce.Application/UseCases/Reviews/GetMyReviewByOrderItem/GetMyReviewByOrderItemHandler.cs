using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Reviews.Common;

namespace E_Commerce.Application.UseCases.Reviews.GetMyReviewByOrderItem;

public class GetMyReviewByOrderItemHandler
    : IRequestHandler<GetMyReviewByOrderItemQuery, ReviewDetailResponse?>
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IOrderItemRepository _orderItemRepo;
    private readonly IOrderRepository _orderRepo;

    public GetMyReviewByOrderItemHandler(
        IReviewRepository reviewRepo,
        IOrderItemRepository orderItemRepo,
        IOrderRepository orderRepo)
    {
        _reviewRepo = reviewRepo;
        _orderItemRepo = orderItemRepo;
        _orderRepo = orderRepo;
    }

    public async Task<ReviewDetailResponse?> Handle(
        GetMyReviewByOrderItemQuery request,
        CancellationToken ct)
    {
        // 1️⃣ Get OrderItem
        var orderItem = await _orderItemRepo
            .GetByIdAsync(request.OrderItemId);

        if (orderItem == null)
            throw new NotFoundException("Order item not found");

        // 2️⃣ Get Order
        var order = await _orderRepo
            .GetByIdAsync(orderItem.OrderId);

        if (order == null)
            throw new NotFoundException("Order not found");

        // 3️⃣ Check ownership
        if (order.CustomerId != request.CustomerId)
            throw new ForbiddenException("You are not allowed to view this review");

        // 4️⃣ Get review
        var review = await _reviewRepo
            .GetByOrderItemIdAsync(request.OrderItemId);

        if (review == null)
            return null; // chưa review

        return new ReviewDetailResponse
        {
            Id = review.Id,
            OrderItemId = review.OrderItemId,
            ProductId = review.ProductId,
            Rating = review.Rating,
            Comment = review.Comment,
            AdminReply = review.AdminReply,
            CreatedAt = review.CreatedAt,
            RepliedAt = review.RepliedAt
        };
    }
}
