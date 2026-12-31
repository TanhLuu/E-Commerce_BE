using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly AppDbContext _db;

    public OrderItemRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(OrderItem item, CancellationToken ct = default)
    {
        await _db.OrderItems.AddAsync(item, ct);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
    public Task<OrderItem?> GetByIdAsync(Guid id)
    => _db.OrderItems
        .Include(x => x.Order)
        .FirstOrDefaultAsync(x => x.Id == id);

}
