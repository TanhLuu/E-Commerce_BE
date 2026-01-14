using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
    Task AddAsync(Cart cart, CancellationToken ct = default);
    void Update(Cart cart);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
