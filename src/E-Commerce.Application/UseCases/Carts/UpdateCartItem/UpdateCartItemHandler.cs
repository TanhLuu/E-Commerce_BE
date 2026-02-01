using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Carts.UpdateCartItem;

public class UpdateCartItemHandler
    : IRequestHandler<UpdateCartItemCommand>
{
    private readonly ICartRepository _cartRepository;

    public UpdateCartItemHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task Handle(
        UpdateCartItemCommand request,
        CancellationToken ct)
    {
        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct)
            ?? throw new Exception("Cart not found");

        var item = cart.Items
            .FirstOrDefault(x => x.Id == request.CartItemId)
            ?? throw new Exception("Cart item not found");

        item.Quantity = request.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        _cartRepository.Update(cart);
        await _cartRepository.SaveChangesAsync(ct);
    }
}
