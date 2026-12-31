using MediatR;
using E_Commerce.Application.Models.Orders.ViewOrderDetail;

namespace E_Commerce.Application.UseCases.Orders.ViewOrderDetail;

/// <summary>
/// <paramref name="CustomerId"/> limits the result to that customer's own order;
/// null means the caller is Admin/Staff.
/// </summary>
public record ViewOrderDetailQuery(Guid OrderId, Guid? CustomerId)
    : IRequest<OrderDetailResponse>;
