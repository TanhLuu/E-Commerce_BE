using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;

    public OrderRepository(AppDbContext db)
    {
        _db = db;
    }

    // ================= CUSTOMER =================
    public Task<Order?> GetByIdAsync(Guid id)
        => _db.Orders
            .Include(x => x.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Order?> GetByIdForUpdateAsync(Guid id, CancellationToken ct = default)
    {
        await _db.Database.ExecuteSqlAsync(
            $"""SELECT 1 FROM orders WHERE "Id" = {id} FOR UPDATE""", ct);

        // Drop any copy read before the lock was taken.
        var stale = _db.Orders.Local.FirstOrDefault(x => x.Id == id);
        if (stale != null)
            await _db.Entry(stale).ReloadAsync(ct);

        return await _db.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId)
        => await _db.Orders
            .Where(x => x.CustomerId == customerId)
            .ToListAsync();

    // ================= ADMIN =================
    public async Task<Order?> GetByIdForAdminAsync(Guid id)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(x => x.Customer)     // 🔥 USER
            .Include(x => x.Items)
                .ThenInclude(i => i.Product)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order?.Customer != null)
        {
            DecryptUser(order.Customer); // 🔐 GIẢI MÃ
        }

        return order;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items)
            .Include(x => x.Payments)
            .ToListAsync();

        orders.ForEach(o =>
        {
            if (o.Customer != null)
                DecryptUser(o.Customer);
        });

        return orders;
    }

    public async Task AddAsync(Order order)
        => await _db.Orders.AddAsync(order);

    // Marks only the order itself: Orders.Update would also overwrite the loaded products.
    public void Update(Order order)
    {
        if (_db.Entry(order).State == EntityState.Detached)
            _db.Entry(order).State = EntityState.Modified;
    }

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();

    // ================= Encryption =================

    private static void DecryptUser(User u)
    {
        u.Email = EncryptionHelper.DecryptDeterministic(u.Email);
        u.FullName = EncryptionHelper.Decrypt(u.FullName);
    }
}
