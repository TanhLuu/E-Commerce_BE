using E_Commerce.Domain.Entities;
using E_Commerce.Domain.ValueObjects;

namespace E_Commerce.Domain.Interfaces;

public interface IPaymentGateway
{
    Task<PaymentGatewayResult> CreatePaymentAsync(
        Order order,
        long orderCode,
        CancellationToken ct = default);
}
