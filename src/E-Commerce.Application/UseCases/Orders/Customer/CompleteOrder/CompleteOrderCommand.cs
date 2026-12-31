using MediatR;

namespace E_Commerce.Application.UseCases.Orders.Customer.CompleteOrder;

public record CompleteOrderCommand(
    Guid OrderId,
    Guid CustomerId
) : IRequest<Unit>;
