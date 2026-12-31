using MediatR;
using E_Commerce.Application.Models.Orders.Admin;

namespace E_Commerce.Application.UseCases.Orders.Admin.ViewOrderDetail;

public record AdminViewOrderDetailQuery(Guid OrderId)
    : IRequest<AdminOrderDetailResponse>;
