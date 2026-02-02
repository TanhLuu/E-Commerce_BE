using MediatR;

namespace E_Commerce.Application.UseCases.Orders.CancelOrder;

/// <summary>
/// Cancel an order (only when status = Pending)
/// Used by: Customer / Admin / Auto-cancel job
/// </summary>
public record CancelOrderCommand(Guid OrderId)
    : IRequest;
