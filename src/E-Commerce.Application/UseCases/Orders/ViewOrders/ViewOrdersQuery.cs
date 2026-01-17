using MediatR;
using E_Commerce.Application.Models.Orders.ViewOrders;

namespace E_Commerce.Application.UseCases.Orders.ViewOrders;

public record ViewOrdersQuery(Guid CustomerId)
    : IRequest<IEnumerable<OrderListResponse>>;
