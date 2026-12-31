using MediatR;

namespace E_Commerce.Application.UseCases.Orders.CancelOrder;

/// <summary>
/// Cancels a pending order. <paramref name="CustomerId"/> is set when the customer cancels
/// their own order and null when Admin/Staff cancel on their behalf.
/// </summary>
public record CancelOrderCommand(Guid OrderId, Guid? CustomerId = null)
    : IRequest;
