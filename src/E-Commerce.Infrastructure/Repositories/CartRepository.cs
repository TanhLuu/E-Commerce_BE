using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;

    public CartRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default)
    {
        return await _db.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId, ct);
    }

    public async Task AddAsync(Cart cart, CancellationToken ct = default)
    {
        await _db.Carts.AddAsync(cart, ct);
    }

    // Marks only the cart itself: Carts.Update would also overwrite the loaded products.
    public void Update(Cart cart)
    {
        if (_db.Entry(cart).State == EntityState.Detached)
            _db.Entry(cart).State = EntityState.Modified;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}
