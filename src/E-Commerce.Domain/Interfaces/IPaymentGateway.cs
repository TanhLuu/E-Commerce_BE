using E_Commerce.Domain.Enums;

namespace E_Commerce.Domain.Interfaces;

public interface IPaymentGateway
{
    Task<(string checkoutUrl, string qrCode)> CreatePaymentAsync(
        long orderCode,
        decimal amount,
        string description,
        DateTime expiresAtUtc);

    Task<PaymentLinkState> GetStateAsync(long orderCode);

    /// <summary>Closes the link so that it can no longer be paid.</summary>
    Task CancelAsync(long orderCode, string reason);
}
