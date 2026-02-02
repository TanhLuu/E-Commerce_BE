using E_Commerce.Domain.Enums;

namespace E_Commerce.Application.Models.Orders.Admin;

public class AdminPaymentResponse
{
    public Guid PaymentId { get; set; }

    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "VND";

    public long OrderCode { get; set; }

    public string? PaymentLinkId { get; set; }
    public string? CheckoutUrl { get; set; }
    public string? QrCode { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
