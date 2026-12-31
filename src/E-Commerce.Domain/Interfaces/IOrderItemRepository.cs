using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IOrderItemRepository
{
    Task<OrderItem?> GetByIdAsync(Guid id);
    Task AddAsync(OrderItem item, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
