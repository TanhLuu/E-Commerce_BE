using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Payments;

public class PaymentListResponse
{
    public Guid PaymentId { get; set; }
    public Guid OrderId { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";

    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
