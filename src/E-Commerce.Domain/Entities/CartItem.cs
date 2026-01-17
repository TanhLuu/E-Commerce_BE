namespace E_Commerce.Domain.Entities;

public class CartItem
{
    public Guid Id { get; set; }
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public bool IsSelected { get; set; } = true;

    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
