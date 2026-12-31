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
            ?? throw new NotFoundException("Cart not found");

        var item = cart.Items
            .FirstOrDefault(x => x.Id == request.CartItemId)
            ?? throw new NotFoundException("Cart item not found");

        if (request.Quantity > item.Product.Stock)
            throw new ConflictException(
                $"Only {item.Product.Stock} item(s) of '{item.Product.Name}' left in stock");

        item.Quantity = request.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        _cartRepository.Update(cart);
        await _cartRepository.SaveChangesAsync(ct);
    }
}
