using MediatR;
using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.UseCases.Orders.Admin.UpdateOrderStatus;

public record UpdateOrderStatusCommand(
    Guid OrderId,
    OrderStatus NewStatus
) : IRequest<Unit>;
