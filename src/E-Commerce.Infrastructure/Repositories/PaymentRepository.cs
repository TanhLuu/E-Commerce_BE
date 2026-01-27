using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _db;

    public PaymentRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Payment payment, CancellationToken ct = default)
    {
        await _db.Payments.AddAsync(payment, ct);
    }

    public async Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        return await _db.Payments
            .FirstOrDefaultAsync(x => x.OrderId == orderId, ct);
    }

    public Task UpdateAsync(Payment payment)
    {
        _db.Payments.Update(payment);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);

    public async Task<Payment?> GetByPaymentLinkIdAsync(
    string paymentLinkId,
    CancellationToken ct = default)
    {
        return await _db.Payments
            .FirstOrDefaultAsync(
                x => x.PaymentLinkId == paymentLinkId,
                ct);
    }

    public async Task<Payment?> GetByOrderCodeAsync(
    long orderCode,
    CancellationToken ct = default)
    {
        return await _db.Payments
            .FirstOrDefaultAsync(x => x.OrderCode == orderCode, ct);
    }


}
