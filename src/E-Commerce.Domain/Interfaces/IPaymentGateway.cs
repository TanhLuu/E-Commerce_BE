namespace E_Commerce.Domain.Interfaces;

public interface IPaymentGateway
{
    Task<(string checkoutUrl, string qrCode)> CreatePaymentAsync(
        long orderCode,
        decimal amount,
        string description);

    Task<bool> VerifyPaymentAsync(long orderCode);
}
