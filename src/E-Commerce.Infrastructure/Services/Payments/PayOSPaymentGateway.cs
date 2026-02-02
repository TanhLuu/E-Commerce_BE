using PayOS;
using PayOS.Models;
using PayOS.Models.V2.PaymentRequests;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Infrastructure.Services.Payments;

public class PayOSPaymentGateway : IPaymentGateway
{
    private readonly PayOSClient _client;

    public PayOSPaymentGateway(PayOSClient client)
    {
        _client = client;
    }

    public async Task<(string checkoutUrl, string qrCode)> CreatePaymentAsync(
    long orderCode,
    decimal amount,
    string description)
    {
        var request = new CreatePaymentLinkRequest
        {
            OrderCode = orderCode,
            Amount = (long)amount,
            Description = description,
            ReturnUrl = $"http://localhost:5173/payment/success?orderCode={orderCode}",
            CancelUrl = $"http://localhost:5173/payment/cancel?orderCode={orderCode}"
        };

        var res = await _client.PaymentRequests.CreateAsync(request);
        return (res.CheckoutUrl, res.QrCode);
    }


    public async Task<bool> VerifyPaymentAsync(long orderCode)
    {
        var info = await _client.PaymentRequests.GetAsync(orderCode);
        return info.Status == PaymentLinkStatus.Paid;
    }
}
