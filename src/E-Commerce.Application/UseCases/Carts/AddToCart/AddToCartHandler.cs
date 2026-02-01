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
        // 🔹 Load cart (TRACKED)
        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct);

        // 🔹 Create cart if not exists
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
        }

        // 🔹 Find existing item
        var item = cart.Items
            .FirstOrDefault(x => x.ProductId == request.ProductId);

        if (item is null)
        {
            // 🔹 NEW ITEM → EF sẽ INSERT
            cart.Items.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }
        else
        {
            // 🔹 EXISTING ITEM → EF sẽ UPDATE
            item.Quantity += request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        // ❌ TUYỆT ĐỐI KHÔNG GỌI Update(cart)
        // EF CHANGE TRACKER TỰ LO

        await _cartRepository.SaveChangesAsync(ct);
    }
}
