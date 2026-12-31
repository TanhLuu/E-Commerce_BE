using E_Commerce.Application.Services;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.Orders.CancelOrder;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly OrderPaymentService _orderPayments;

    public CancelOrderHandler(
        IOrderRepository orderRepository,
        OrderPaymentService orderPayments)
    {
        _orderRepository = orderRepository;
        _orderPayments = orderPayments;
    }

    public async Task Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);

        if (order is null ||
            (request.CustomerId is not null && order.CustomerId != request.CustomerId))
            throw new NotFoundException("Order not found");

        await _orderPayments.CancelOrderAsync(order.Id, "Order cancelled", ct);
    }
}
