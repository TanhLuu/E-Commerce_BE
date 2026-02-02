using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Orders.ViewOrders;

namespace E_Commerce.Application.UseCases.Orders.Admin.ViewAllOrders;

public class ViewAllOrdersHandler
    : IRequestHandler<ViewAllOrdersQuery, IEnumerable<OrderListResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public ViewAllOrdersHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IEnumerable<OrderListResponse>> Handle(
        ViewAllOrdersQuery request,
        CancellationToken ct)
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders.Select(x => new OrderListResponse
        {
            OrderId = x.Id,
            Status = x.Status,
            TotalAmount = x.TotalAmount,
            CreatedAt = x.CreatedAt
        });
    }
}
