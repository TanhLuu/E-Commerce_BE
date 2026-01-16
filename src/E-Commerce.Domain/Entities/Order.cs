using E_Commerce.Domain.Enums;

namespace E_Commerce.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } 
    public decimal TotalAmount { get; set; }
    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User Customer { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
