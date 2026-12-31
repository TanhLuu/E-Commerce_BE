using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IConversationRepository
{
    // =========================
    // BASIC
    // =========================
    Task<Conversation?> GetByIdAsync(Guid id);

    // =========================
    // CUSTOMER
    // =========================

    /// <summary>
    /// Lấy conversation đang Open (hoặc Waiting) của customer
    /// Dùng khi customer gửi message mới
    /// </summary>
    Task<Conversation?> GetOpenByCustomerAsync(Guid customerId);

    /// <summary>
    /// Inbox của customer (tất cả conversation – open + closed)
    /// </summary>
    Task<IEnumerable<Conversation>> GetCustomerInboxAsync(Guid customerId);

    /// <summary>
    /// Lịch sử chat đã Close của customer
    /// </summary>
    Task<IEnumerable<Conversation>> GetClosedByCustomerAsync(Guid customerId);

    // =========================
    // STAFF / ADMIN
    // =========================

    /// <summary>
    /// Inbox đang xử lý của staff/admin
    /// </summary>
    Task<IEnumerable<Conversation>> GetStaffInboxAsync(Guid staffId);

    /// <summary>
    /// Lịch sử conversation đã Close của staff/admin
    /// </summary>
    Task<IEnumerable<Conversation>> GetClosedByStaffAsync(Guid staffId);

    /// <summary>
    /// Đếm số conversation Open của staff/admin
    /// </summary>
    Task<int> CountOpenByStaffAsync(Guid staffId);

    // =========================
    // ASSIGN
    // =========================

    /// <summary>
    /// Conversation chưa assign (Waiting)
    /// </summary>
    Task<IEnumerable<Conversation>> GetUnassignedWaitingAsync();

    // =========================
    // COMMAND
    // =========================
    Task AddAsync(Conversation conversation);
    Task UpdateAsync(Conversation conversation);
    Task<int> SaveChangesAsync();
}
