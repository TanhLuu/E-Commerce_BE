using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IReviewRepository
{
    // ================= QUERY =================

    Task<Review?> GetByIdAsync(Guid id); // View (NoTracking)

    Task<Review?> GetByOrderItemIdAsync(Guid orderItemId);

    Task<IEnumerable<Review>> GetAllAsync();

    Task<IEnumerable<Review>> GetForAdminAsync(bool? replied);

    // ================= COMMAND =================

    Task<Review?> GetByIdForUpdateAsync(Guid id); // 🔥 TRACKING

    Task AddAsync(Review review);

    void Remove(Review review);

    Task<int> SaveChangesAsync();
    Task<IEnumerable<Review>> GetByCustomerIdAsync(Guid customerId);

    Task<IEnumerable<Review>> GetByProductIdAsync(Guid productId);

}
