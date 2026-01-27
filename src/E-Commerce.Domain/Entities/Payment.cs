using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;

public class Payment
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";

    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }

    // ===== PAYOS =====
    public long OrderCode { get; set; }            // 🔥 BẮT BUỘC
    public string? PaymentLinkId { get; set; }
    public string? CheckoutUrl { get; set; }
    public string? QrCode { get; set; }

    public string? ProviderTransactionId { get; set; }
    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
