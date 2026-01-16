using MediatR;

namespace E_Commerce.Application.UseCases.Orders.CancelOrder;

public record CancelOrderCommand(Guid OrderId)
    : IRequest;
