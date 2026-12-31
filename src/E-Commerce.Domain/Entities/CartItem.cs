using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Entities;

public class CartItem
{
    public Guid Id { get; set; }

    // 🔥 FK
    public Guid CartId { get; set; }

    // 🔥 Navigation
    public Cart Cart { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public bool IsSelected { get; set; } = true;
}
