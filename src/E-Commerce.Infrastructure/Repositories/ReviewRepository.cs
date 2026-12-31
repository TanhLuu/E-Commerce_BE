using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using E_Commerce.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _db;

    public ReviewRepository(AppDbContext db)
    {
        _db = db;
    }

    // =====================================================
    // ======================= QUERY =======================
    // =====================================================

    public async Task<Review?> GetByIdAsync(Guid id)
    {
        var review = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (review?.Customer != null)
            SafeDecryptUser(review.Customer);

        return review;
    }

    public async Task<Review?> GetByOrderItemIdAsync(Guid orderItemId)
    {
        var review = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.OrderItemId == orderItemId);

        if (review?.Customer != null)
            SafeDecryptUser(review.Customer);

        return review;
    }

    public async Task<IEnumerable<Review>> GetAllAsync()
    {
        var reviews = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        foreach (var review in reviews)
        {
            if (review.Customer != null)
                SafeDecryptUser(review.Customer);
        }

        return reviews;
    }

    public async Task<IEnumerable<Review>> GetForAdminAsync(bool? replied)
    {
        var query = _db.Reviews
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Product)
            .OrderByDescending(x => x.CreatedAt)
            .AsQueryable();

        if (replied == true)
            query = query.Where(x => x.AdminReply != null);

        if (replied == false)
            query = query.Where(x => x.AdminReply == null);

        var reviews = await query.ToListAsync();

        foreach (var review in reviews)
        {
            if (review.Customer != null)
                SafeDecryptUser(review.Customer);
        }

        return reviews;
    }

    // =====================================================
    // ======================= COMMAND =====================
    // =====================================================

    // 🔥 TRACKING VERSION – dùng cho UPDATE / REPLY
    public async Task<Review?> GetByIdForUpdateAsync(Guid id)
    {
        return await _db.Reviews
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Review review)
    {
        await _db.Reviews.AddAsync(review);
    }

    public void Remove(Review review)
    {
        _db.Reviews.Remove(review);
    }

    public Task<int> SaveChangesAsync()
    {
        return _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<Review>> GetByCustomerIdAsync(Guid customerId)
    {
        var reviews = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.Customer)
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        foreach (var review in reviews)
        {
            if (review.Customer != null)
                SafeDecryptUser(review.Customer);
        }

        return reviews;
    }

    public async Task<IEnumerable<Review>> GetByProductIdAsync(Guid productId)
    {
        var reviews = await _db.Reviews
            .AsNoTracking()
            .Include(x => x.Customer)
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        foreach (var review in reviews)
        {
            if (review.Customer != null)
                SafeDecryptUser(review.Customer);
        }

        return reviews;
    }


    // =====================================================
    // ==================== SAFE DECRYPT ===================
    // =====================================================

    private static void SafeDecryptUser(User user)
    {
        if (!string.IsNullOrWhiteSpace(user.Email)
            && LooksLikeBase64(user.Email))
        {
            user.Email =
                EncryptionHelper.DecryptDeterministic(user.Email);
        }

        if (!string.IsNullOrWhiteSpace(user.FullName)
            && LooksLikeBase64(user.FullName))
        {
            user.FullName =
                EncryptionHelper.Decrypt(user.FullName);
        }
    }

    private static bool LooksLikeBase64(string value)
    {
        Span<byte> buffer = new Span<byte>(new byte[value.Length]);
        return Convert.TryFromBase64String(value, buffer, out _);
    }
}
