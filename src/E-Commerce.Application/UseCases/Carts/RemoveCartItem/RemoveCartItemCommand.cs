using MediatR;

namespace E_Commerce.Application.UseCases.Carts.RemoveCartItem;

public record RemoveCartItemCommand(
    Guid CustomerId,
    Guid CartItemId
) : IRequest;
