using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Orders.Admin;

public class AdminOrderDetailResponse
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = null!;
    public string CustomerEmail { get; set; } = null!;

    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }

    public string Address { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<AdminOrderItemResponse> Items { get; set; } = new();
    public List<AdminPaymentResponse> Payments { get; set; } = new();
}
