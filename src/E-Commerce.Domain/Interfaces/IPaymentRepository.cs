using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(
        Guid paymentId,
        CancellationToken ct = default);

    /// <summary>Latest payment of an order.</summary>
    Task<Payment?> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken ct = default);

    Task<List<Payment>> GetPendingByOrderIdAsync(
        Guid orderId,
        CancellationToken ct = default);

    Task ReloadAsync(Payment payment, CancellationToken ct = default);

    // 🔥 BỔ SUNG THIẾU
    Task<Payment?> GetByOrderCodeAsync(
        long orderCode,
        CancellationToken ct = default);

    Task<List<Payment>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken ct = default);

    Task<List<Payment>> GetAllAsync(
        CancellationToken ct = default);

    Task<List<Payment>> GetExpiredPendingAsync(
        DateTime now,
        CancellationToken ct = default);

    Task AddAsync(Payment payment, CancellationToken ct = default);
    Task UpdateAsync(Payment payment);
    Task SaveChangesAsync(CancellationToken ct = default);
}
