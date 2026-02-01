using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Carts.ViewCart;

namespace E_Commerce.Application.UseCases.Carts.ViewCart;

public class ViewCartHandler
    : IRequestHandler<ViewCartQuery, ViewCartResponse>
{
    private readonly ICartRepository _cartRepository;

    public ViewCartHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<ViewCartResponse> Handle(
        ViewCartQuery request,
        CancellationToken ct)
    {
        var cart = await _cartRepository
            .GetByCustomerIdAsync(request.CustomerId, ct);

        if (cart is null)
        {
            return new ViewCartResponse
            {
                Items = Enumerable.Empty<ViewCartItemResponse>()
            };
        }

        return new ViewCartResponse
        {
            CartId = cart.Id,

            Items = cart.Items.Select(x => new ViewCartItemResponse
            {
                CartItemId = x.Id,                 
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                Price = x.Product.Price,
                Quantity = x.Quantity,
                IsSelected = x.IsSelected          
            })
        };
    }
}
