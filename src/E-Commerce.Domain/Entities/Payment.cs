using E_Commerce.Domain.Enums;

namespace E_Commerce.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";

    // 🔥 ENUM ở CODE
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }

    public string? ProviderTransactionId { get; set; }
    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
