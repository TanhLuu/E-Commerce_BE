using PayOS;
using PayOS.Models.V2.PaymentRequests;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Domain.ValueObjects;

namespace E_Commerce.Infrastructure.Services.Payments;

public class PayOSPaymentGateway : IPaymentGateway
{
    private readonly PayOSClient _client;

    public PayOSPaymentGateway(PayOSClient client)
    {
        _client = client;
    }

    public async Task<PaymentGatewayResult> CreatePaymentAsync(
    Order order,
    long orderCode,
    CancellationToken ct = default)
    {
        if (order.TotalAmount <= 0)
            throw new InvalidOperationException("Order amount must be greater than 0");

        var request = new CreatePaymentLinkRequest
        {
            OrderCode = orderCode, // 🔥 DÙNG TỪ HANDLER
            Amount = (long)order.TotalAmount,
            Description = order.Id.ToString()[..8], // <= 25 ký tự (PayOS rule)
            ReturnUrl = "https://example.com/success",
            CancelUrl = "https://example.com/cancel"
        };

        var response = await _client.PaymentRequests.CreateAsync(request);

        return new PaymentGatewayResult(
            response.PaymentLinkId,
            response.CheckoutUrl,
            response.QrCode
        );
    }


}
