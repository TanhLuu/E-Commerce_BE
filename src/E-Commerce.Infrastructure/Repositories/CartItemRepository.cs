using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;

namespace E_Commerce.Infrastructure.Repositories;

public class CartItemRepository : ICartItemRepository
{
    private readonly AppDbContext _db;

    public CartItemRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(CartItem item, CancellationToken ct = default)
    {
        await _db.CartItems.AddAsync(item, ct);
    }

    public void Remove(CartItem item)
    {
        _db.CartItems.Remove(item);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}
