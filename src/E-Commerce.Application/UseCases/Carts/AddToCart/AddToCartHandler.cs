using E_Commerce.Application.UseCases.Carts.AddToCart;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using MediatR;

public class AddToCartHandler : IRequestHandler<AddToCartCommand>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IProductRepository _productRepository;

    public AddToCartHandler(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _productRepository = productRepository;
    }

    public async Task Handle(AddToCartCommand request, CancellationToken ct)
    {
        var product = await _productRepository.GetActiveByIdAsync(request.ProductId)
            ?? throw new NotFoundException("Product not found");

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

        if ((long)(item?.Quantity ?? 0) + request.Quantity > product.Stock)
            throw new ConflictException($"Only {product.Stock} item(s) of '{product.Name}' left in stock");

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
