using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IReviewRepository
{
    Task<Review?> GetByOrderItemIdAsync(Guid orderItemId);
    Task AddAsync(Review review);
    Task<int> SaveChangesAsync();
}
