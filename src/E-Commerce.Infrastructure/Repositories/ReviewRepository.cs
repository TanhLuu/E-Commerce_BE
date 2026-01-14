using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _db;
    public ReviewRepository(AppDbContext db) => _db = db;

    public Task<Review?> GetByOrderItemIdAsync(Guid orderItemId)
        => _db.Reviews.FirstOrDefaultAsync(x => x.OrderItemId == orderItemId);

    public async Task AddAsync(Review review)
        => await _db.Reviews.AddAsync(review);

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
