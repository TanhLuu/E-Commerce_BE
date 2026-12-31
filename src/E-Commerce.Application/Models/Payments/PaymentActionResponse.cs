using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Payments;

public class PaymentActionResponse
{
    public Guid PaymentId { get; set; }
    public Guid OrderId { get; set; }

    public PaymentStatus PaymentStatus { get; set; }
    public OrderStatus OrderStatus { get; set; }

    public DateTime UpdatedAt { get; set; }
}
