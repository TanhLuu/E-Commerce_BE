using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Orders.ViewOrderDetail;

public class OrderDetailResponse
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }

    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public IEnumerable<OrderItemResponse> Items { get; set; }
        = Enumerable.Empty<OrderItemResponse>();
}
