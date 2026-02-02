using MediatR;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Orders.Admin.UpdateOrderStatus;

public class UpdateOrderStatusHandler
    : IRequestHandler<UpdateOrderStatusCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;

    public UpdateOrderStatusHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Unit> Handle(
        UpdateOrderStatusCommand request,
        CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId)
            ?? throw new Exception("Order not found");

        // ❌ Admin/Staff KHÔNG được Complete
        if (request.NewStatus == OrderStatus.Completed)
            throw new Exception("Admin/Staff cannot complete order");

        order.Status = request.NewStatus;
        order.UpdatedAt = DateTime.UtcNow;

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync();

        return Unit.Value;
    }
}
