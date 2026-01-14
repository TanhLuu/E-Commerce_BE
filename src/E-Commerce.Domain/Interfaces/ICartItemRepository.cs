using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface ICartItemRepository
{
    Task AddAsync(CartItem item, CancellationToken ct = default);
    void Remove(CartItem item);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
