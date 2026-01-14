using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId);
    Task AddAsync(Order order);
    void Update(Order order);
    Task<int> SaveChangesAsync();
}
