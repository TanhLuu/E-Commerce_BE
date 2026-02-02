using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Payments;

public class PaymentDetailResponse
{
    public Guid PaymentId { get; set; }
    public Guid OrderId { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";

    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }

    // ===== PAYOS =====
    public long OrderCode { get; set; }
    public string? CheckoutUrl { get; set; }
    public string? QrCode { get; set; }
    public string? PaymentLinkId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
