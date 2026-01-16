using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Orders.ViewOrders;

public class OrderListResponse
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
