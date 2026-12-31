namespace E_Commerce.Domain.ValueObjects;

/// <summary>
/// Kết quả trả về từ cổng thanh toán (PayOS, VNPay, Stripe, ...)
/// Domain-level abstraction
/// </summary>
public class PaymentGatewayResult
{
    public string ExternalPaymentId { get; }
    public string CheckoutUrl { get; }
    public string QrCode { get; }

    public PaymentGatewayResult(
        string externalPaymentId,
        string checkoutUrl,
        string qrCode)
    {
        ExternalPaymentId = externalPaymentId;
        CheckoutUrl = checkoutUrl;
        QrCode = qrCode;
    }
}
