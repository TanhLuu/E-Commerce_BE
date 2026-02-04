using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _db;
    public MessageRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Message>> GetByConversationAsync(Guid conversationId)
        => await _db.Messages
            .Where(x => x.ConversationId == conversationId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();

    public Task AddAsync(Message message)
        => _db.Messages.AddAsync(message).AsTask();

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();

    public async Task MarkAsReadAsync(
    Guid conversationId,
    Guid readerId)
    {
        var unreadMessages = await _db.Messages
            .Where(x =>
                x.ConversationId == conversationId &&
                x.SenderId != readerId &&
                !x.IsRead)
            .ToListAsync();

        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
        }
    }

}
