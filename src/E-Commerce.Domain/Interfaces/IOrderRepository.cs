using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IOrderRepository
{
    // CUSTOMER
    Task<Order?> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId);

    // ADMIN
    Task<Order?> GetByIdForAdminAsync(Guid id);
    Task<IEnumerable<Order>> GetAllAsync();

    Task AddAsync(Order order);
    void Update(Order order);
    Task<int> SaveChangesAsync();
}
