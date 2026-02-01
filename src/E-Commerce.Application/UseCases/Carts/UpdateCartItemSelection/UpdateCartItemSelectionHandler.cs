using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Carts.UpdateCartItemSelection;

public class UpdateCartItemSelectionHandler
    : IRequestHandler<UpdateCartItemSelectionCommand>
{
    private readonly ICartRepository _cartRepository;

    public UpdateCartItemSelectionHandler(
        ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task Handle(
        UpdateCartItemSelectionCommand request,
        CancellationToken ct)
    {
        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct)
            ?? throw new Exception("Cart not found");

        var item = cart.Items
            .FirstOrDefault(x => x.Id == request.CartItemId)
            ?? throw new Exception("Cart item not found");

        item.IsSelected = request.IsSelected;
        cart.UpdatedAt = DateTime.UtcNow;

        // ❌ KHÔNG Update(cart)
        await _cartRepository.SaveChangesAsync(ct);
    }
}
