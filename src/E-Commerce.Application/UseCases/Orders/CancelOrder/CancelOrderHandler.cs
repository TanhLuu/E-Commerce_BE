using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Orders.CancelOrder;

public class CancelOrderHandler
    : IRequestHandler<CancelOrderCommand>
{
    private readonly IOrderRepository _orderRepository;

    public CancelOrderHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task Handle(
        CancelOrderCommand request,
        CancellationToken ct)
    {
        var order = await _orderRepository
            .GetByIdAsync(request.OrderId)
            ?? throw new Exception("Order not found");

        if (order.Status == OrderStatus.Shipped ||
            order.Status == OrderStatus.Delivered ||
            order.Status == OrderStatus.Completed)
        {
            throw new Exception("Order cannot be cancelled at this stage");
        }

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync();
    }
}
