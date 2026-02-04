using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Enums;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly AppDbContext _db;

    public ConversationRepository(AppDbContext db)
    {
        _db = db;
    }

    // =========================
    // BASIC
    // =========================

    public Task<Conversation?> GetByIdAsync(Guid id)
        => _db.Conversations
            .FirstOrDefaultAsync(x => x.Id == id);

    // =========================
    // CUSTOMER
    // =========================

    public async Task<Conversation?> GetOpenByCustomerAsync(Guid customerId)
        => await _db.Conversations
            .FirstOrDefaultAsync(x =>
                x.CustomerId == customerId &&
                x.Status != ConversationStatus.Closed);

    public async Task<IEnumerable<Conversation>> GetCustomerInboxAsync(Guid customerId)
        => await _db.Conversations
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Conversation>> GetClosedByCustomerAsync(Guid customerId)
        => await _db.Conversations
            .Where(x =>
                x.CustomerId == customerId &&
                x.Status == ConversationStatus.Closed)
            .OrderByDescending(x => x.ClosedAt)
            .ToListAsync();

    // =========================
    // STAFF / ADMIN
    // =========================

    public async Task<IEnumerable<Conversation>> GetStaffInboxAsync(Guid staffId)
        => await _db.Conversations
            .Where(x =>
                x.AssignedStaffId == staffId &&
                x.Status == ConversationStatus.Open)
            .OrderByDescending(x => x.AssignedAt)
            .ToListAsync();

    public async Task<IEnumerable<Conversation>> GetClosedByStaffAsync(Guid staffId)
        => await _db.Conversations
            .Where(x =>
                x.AssignedStaffId == staffId &&
                x.Status == ConversationStatus.Closed)
            .OrderByDescending(x => x.ClosedAt)
            .ToListAsync();

    public async Task<int> CountOpenByStaffAsync(Guid staffId)
        => await _db.Conversations.CountAsync(x =>
            x.AssignedStaffId == staffId &&
            x.Status == ConversationStatus.Open);

    // =========================
    // ASSIGN
    // =========================

    public async Task<IEnumerable<Conversation>> GetUnassignedWaitingAsync()
        => await _db.Conversations
            .Where(x =>
                x.AssignedStaffId == null &&
                x.Status == ConversationStatus.Waiting)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();

    // =========================
    // COMMAND
    // =========================

    public Task AddAsync(Conversation conversation)
        => _db.Conversations.AddAsync(conversation).AsTask();

    public Task UpdateAsync(Conversation conversation)
    {
        _db.Conversations.Update(conversation);
        return Task.CompletedTask;
    }

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
