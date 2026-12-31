using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Orders.ViewOrderDetail;

namespace E_Commerce.Application.UseCases.Orders.ViewOrderDetail;

public class ViewOrderDetailHandler
    : IRequestHandler<ViewOrderDetailQuery, OrderDetailResponse>
{
    private readonly IOrderRepository _orderRepository;

    public ViewOrderDetailHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDetailResponse> Handle(
        ViewOrderDetailQuery request,
        CancellationToken ct)
    {
        var order = await _orderRepository
            .GetByIdAsync(request.OrderId)
            ?? throw new NotFoundException("Order not found");

        if (request.CustomerId is not null && order.CustomerId != request.CustomerId)
            throw new NotFoundException("Order not found");

        return new OrderDetailResponse
        {
            OrderId = order.Id,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            Address = order.Address,
            PhoneNumber = order.PhoneNumber,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(x => new OrderItemResponse
            {
                OrderItemId = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                Price = x.Price,
                Quantity = x.Quantity
            })
        };
    }
}
