using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Orders.ViewOrders;

namespace E_Commerce.Application.UseCases.Orders.ViewOrders;

public class ViewOrdersHandler
    : IRequestHandler<ViewOrdersQuery, IEnumerable<OrderListResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public ViewOrdersHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IEnumerable<OrderListResponse>> Handle(
        ViewOrdersQuery request,
        CancellationToken ct)
    {
        var orders = await _orderRepository
            .GetByCustomerIdAsync(request.CustomerId);

        return orders.Select(x => new OrderListResponse
        {
            OrderId = x.Id,
            Status = x.Status,
            TotalAmount = x.TotalAmount,
            CreatedAt = x.CreatedAt
        });
    }
}
