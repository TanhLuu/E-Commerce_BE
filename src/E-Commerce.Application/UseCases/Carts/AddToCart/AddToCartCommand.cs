using MediatR;

namespace E_Commerce.Application.UseCases.Carts.AddToCart;

public record AddToCartCommand(
    Guid CustomerId,
    Guid ProductId,
    int Quantity
) : IRequest;
