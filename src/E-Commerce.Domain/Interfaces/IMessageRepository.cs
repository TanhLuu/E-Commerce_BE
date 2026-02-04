using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IMessageRepository
{
    Task<IEnumerable<Message>> GetByConversationAsync(Guid conversationId);

    Task MarkAsReadAsync(
        Guid conversationId,
        Guid readerId);

    Task AddAsync(Message message);
    Task<int> SaveChangesAsync();
}

