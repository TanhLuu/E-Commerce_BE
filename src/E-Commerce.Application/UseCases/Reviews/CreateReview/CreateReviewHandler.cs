using MediatR;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.UseCases.Reviews.CreateReview;

public class CreateReviewHandler
    : IRequestHandler<CreateReviewCommand>
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IOrderItemRepository _orderItemRepo;
    private readonly IOrderRepository _orderRepo;

    public CreateReviewHandler(
        IReviewRepository reviewRepo,
        IOrderItemRepository orderItemRepo,
        IOrderRepository orderRepo)
    {
        _reviewRepo = reviewRepo;
        _orderItemRepo = orderItemRepo;
        _orderRepo = orderRepo;
    }

    public async Task Handle(
        CreateReviewCommand request,
        CancellationToken ct)
    {
        // 1️⃣ Validate rating
        if (request.Rating < 1 || request.Rating > 5)
            throw new BadRequestException("Rating must be between 1 and 5");

        // 2️⃣ Get OrderItem
        var orderItem = await _orderItemRepo
            .GetByIdAsync(request.OrderItemId);

        if (orderItem == null)
            throw new NotFoundException("Order item not found");

        // 3️⃣ Get Order
        var order = await _orderRepo
            .GetByIdAsync(orderItem.OrderId);

        if (order == null)
            throw new NotFoundException("Order not found");

        // 4️⃣ Check ownership
        if (order.CustomerId != request.CustomerId)
            throw new ForbiddenException("You are not allowed to review this order");

        // 5️⃣ Optional: Check order status
        var canReview =
            order.Status == OrderStatus.Delivered
            || order.Status == OrderStatus.Completed;

                if (!canReview)
                    throw new ConflictException(
                        "You can only review delivered or completed orders");


        // 6️⃣ Check duplicate review
        var existingReview =
            await _reviewRepo
                .GetByOrderItemIdAsync(request.OrderItemId);

        if (existingReview != null)
            throw new ConflictException("This product has already been reviewed");

        // 7️⃣ Create review
        var review = new Review
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            ProductId = orderItem.ProductId,
            OrderItemId = orderItem.Id,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepo.AddAsync(review);
        await _reviewRepo.SaveChangesAsync();
    }
}
