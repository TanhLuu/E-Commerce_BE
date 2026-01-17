using MediatR;

namespace E_Commerce.Application.UseCases.Carts.UpdateCartItemSelection;

public record UpdateCartItemSelectionCommand(
    Guid CustomerId,
    Guid CartItemId,
    bool IsSelected
) : IRequest;
