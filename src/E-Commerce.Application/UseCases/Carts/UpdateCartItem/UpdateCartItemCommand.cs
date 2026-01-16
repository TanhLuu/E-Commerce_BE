using MediatR;

namespace E_Commerce.Application.UseCases.Carts.UpdateCartItem;

public record UpdateCartItemCommand(
    Guid CustomerId,
    Guid CartItemId,
    int Quantity
) : IRequest;
