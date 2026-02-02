using MediatR;
using E_Commerce.Application.Models.Orders.ViewOrders;

namespace E_Commerce.Application.UseCases.Orders.Admin.ViewAllOrders;

public record ViewAllOrdersQuery()
    : IRequest<IEnumerable<OrderListResponse>>;
