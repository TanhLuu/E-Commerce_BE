using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IPaymentRepository
{
    Task AddAsync(Payment payment, CancellationToken ct = default);
    Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task UpdateAsync(Payment payment);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<Payment?> GetByPaymentLinkIdAsync(
    string paymentLinkId,
    CancellationToken ct = default);
    Task<Payment?> GetByOrderCodeAsync(long orderCode, CancellationToken ct = default);


}
