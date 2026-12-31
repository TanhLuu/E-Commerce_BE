using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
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

    public Task<Payment?> GetByIdAsync(Guid paymentId, CancellationToken ct = default)
        => _db.Payments
            .Include(x => x.Order)
            .FirstOrDefaultAsync(x => x.Id == paymentId, ct);

    public Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
        => _db.Payments
            .Include(x => x.Order)
            .Where(x => x.OrderId == orderId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public Task<List<Payment>> GetPendingByOrderIdAsync(Guid orderId, CancellationToken ct = default)
        => _db.Payments
            .Where(x => x.OrderId == orderId && x.Status == PaymentStatus.Pending)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public Task ReloadAsync(Payment payment, CancellationToken ct = default)
        => _db.Entry(payment).ReloadAsync(ct);

    public Task<List<Payment>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default)
        => _db.Payments
            .Include(x => x.Order)
            .Where(x => x.Order.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public Task<List<Payment>> GetAllAsync(CancellationToken ct = default)
        => _db.Payments
            .Include(x => x.Order)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public Task<List<Payment>> GetExpiredPendingAsync(DateTime now, CancellationToken ct = default)
        => _db.Payments
            .Include(x => x.Order)
            .Where(x =>
                x.Method == PaymentMethod.PayOS &&
                x.Status == PaymentStatus.Pending &&
                x.ExpiredAt <= now)
            .ToListAsync(ct);

    public async Task AddAsync(Payment payment, CancellationToken ct = default)
        => await _db.Payments.AddAsync(payment, ct);

    public Task UpdateAsync(Payment payment)
    {
        if (_db.Entry(payment).State == EntityState.Detached)
            _db.Entry(payment).State = EntityState.Modified;

        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);

    public Task<Payment?> GetByOrderCodeAsync(
    long orderCode,
    CancellationToken ct = default)
    => _db.Payments
        .Include(x => x.Order)
        .FirstOrDefaultAsync(x => x.OrderCode == orderCode, ct);

}
