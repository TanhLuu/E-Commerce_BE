using MediatR;
using E_Commerce.Application.Models.Orders.ViewOrderDetail;

namespace E_Commerce.Application.UseCases.Orders.ViewOrderDetail;

public record ViewOrderDetailQuery(Guid OrderId)
    : IRequest<OrderDetailResponse>;
