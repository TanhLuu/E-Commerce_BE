using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _db;
    public MessageRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Message>> GetByCustomerIdAsync(Guid customerId)
        => await _db.Messages
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Message message)
        => await _db.Messages.AddAsync(message);

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
