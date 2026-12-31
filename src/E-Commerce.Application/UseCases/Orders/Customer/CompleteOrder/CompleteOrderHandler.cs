using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Orders.Customer.CompleteOrder;

public class CompleteOrderHandler
    : IRequestHandler<CompleteOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;

    public CompleteOrderHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Unit> Handle(
        CompleteOrderCommand request,
        CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId)
            ?? throw new NotFoundException("Order not found");

        if (order.CustomerId != request.CustomerId)
            throw new ForbiddenException();

        if (order.Status != OrderStatus.Delivered)
            throw new ConflictException("Order must be Delivered before completing");

        order.Status = OrderStatus.Completed;
        order.UpdatedAt = DateTime.UtcNow;

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync();

        return Unit.Value;
    }
}
