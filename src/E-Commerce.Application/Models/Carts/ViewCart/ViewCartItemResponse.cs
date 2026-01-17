namespace E_Commerce.Application.Models.Carts.ViewCart;

public class ViewCartItemResponse
{
    public Guid CartItemId { get; set; }
    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }

    public int Quantity { get; set; }
    public bool IsSelected { get; set; }
    public decimal Total => Price * Quantity;
}
