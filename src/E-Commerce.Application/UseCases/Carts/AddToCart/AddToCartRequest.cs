namespace E_Commerce.Application.UseCases.Carts.AddToCart;

/// <summary>Request body. The customer always comes from the access token.</summary>
public record AddToCartRequest(Guid ProductId, int Quantity);
