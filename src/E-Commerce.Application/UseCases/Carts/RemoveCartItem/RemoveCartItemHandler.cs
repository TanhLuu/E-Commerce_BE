using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Carts.RemoveCartItem;

public class RemoveCartItemHandler
    : IRequestHandler<RemoveCartItemCommand>
{
    private readonly ICartRepository _cartRepository;

    public RemoveCartItemHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task Handle(
        RemoveCartItemCommand request,
        CancellationToken ct)
    {
        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct)
            ?? throw new NotFoundException("Cart not found");

        var item = cart.Items
            .FirstOrDefault(x => x.Id == request.CartItemId)
            ?? throw new NotFoundException("Cart item not found");

        cart.Items.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;

        _cartRepository.Update(cart);
        await _cartRepository.SaveChangesAsync(ct);
    }
}
