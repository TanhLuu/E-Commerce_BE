using MediatR;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Carts.AddToCart;

public class AddToCartHandler : IRequestHandler<AddToCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public AddToCartHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken ct)
    {
        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct);

        if (cart is null)
        {
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                CreatedAt = DateTime.UtcNow
            };

            await _cartRepository.AddAsync(cart, ct);
        }

        var item = cart.Items
            .FirstOrDefault(x => x.ProductId == request.ProductId);

        if (item is null)
        {
            cart.Items.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }
        else
        {
            item.Quantity += request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        _cartRepository.Update(cart);
        await _cartRepository.SaveChangesAsync(ct);
    }
}
