using MediatR;
using E_Commerce.Application.Models.Orders.Checkout;

namespace E_Commerce.Application.UseCases.Orders.Checkout;

public record CheckoutCommand(
    Guid CustomerId,
    CheckoutRequest Request
) : IRequest<Guid>;
