using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IMessageRepository
{
    Task<IEnumerable<Message>> GetByCustomerIdAsync(Guid customerId);
    Task AddAsync(Message message);
    Task<int> SaveChangesAsync();
}
