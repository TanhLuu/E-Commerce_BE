using E_Commerce.Application.UseCases.Carts.AddToCart;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using MediatR;

public class AddToCartHandler : IRequestHandler<AddToCartCommand>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;

    public AddToCartHandler(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken ct)
    {
        if (request.Quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than 0");

        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct);

        if (cart is null)
        {
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _cartRepository.AddAsync(cart, ct);
            await _cartRepository.SaveChangesAsync(ct); // 🔥 SAVE TRƯỚC
        }

        var item = cart.Items
            .FirstOrDefault(x => x.ProductId == request.ProductId);

        if (item is null)
        {
            // ✅ INSERT ĐÚNG CÁCH
            var newItem = new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                IsSelected = true
            };

            await _cartItemRepository.AddAsync(newItem, ct);
        }
        else
        {
            // ✅ UPDATE SAFE
            item.Quantity += request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _cartRepository.SaveChangesAsync(ct);
    }
}
