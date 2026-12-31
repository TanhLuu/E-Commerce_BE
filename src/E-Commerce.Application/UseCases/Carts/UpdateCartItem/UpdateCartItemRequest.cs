namespace E_Commerce.Application.UseCases.Carts.UpdateCartItem;

/// <summary>Request body. The customer always comes from the access token.</summary>
public record UpdateCartItemRequest(Guid CartItemId, int Quantity);
