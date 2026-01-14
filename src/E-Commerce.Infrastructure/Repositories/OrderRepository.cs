using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;

    public Task<Order?> GetByIdAsync(Guid id)
        => _db.Orders
            .Include(x => x.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId)
        => await _db.Orders.Where(x => x.CustomerId == customerId).ToListAsync();

    public async Task AddAsync(Order order)
        => await _db.Orders.AddAsync(order);

    public void Update(Order order)
        => _db.Orders.Update(order);

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
