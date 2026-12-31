using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    // =====================================================
    // ADMIN / STAFF – XEM TẤT CẢ (KỂ CẢ IsActive = false)
    // =====================================================

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await _db.Products
            .Include(x => x.Images)
            .Include(x => x.Category)
            .ToListAsync();

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _db.Products
            .Include(x => x.Images)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

    // =====================================================
    // CUSTOMER – CHỈ XEM IsActive = true
    // =====================================================

    public async Task<IEnumerable<Product>> GetAllActiveAsync()
        => await _db.Products
            .Where(x => x.IsActive)
            .Include(x => x.Images)
            .Include(x => x.Category)
            .ToListAsync();

    public async Task<Product?> GetActiveByIdAsync(Guid id)
        => await _db.Products
            .Include(x => x.Images)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

    // =====================================================
    // CATEGORY (CUSTOMER)
    // =====================================================

    public async Task<IEnumerable<Product>> GetByCategoryIdAsync(Guid categoryId)
        => await _db.Products
            .Where(x => x.CategoryId == categoryId && x.IsActive)
            .Include(x => x.Images)
            .ToListAsync();

    // =====================================================
    // CRUD
    // =====================================================

    public async Task AddAsync(Product product)
        => await _db.Products.AddAsync(product);

    public void Update(Product product)
    {
        if (_db.Entry(product).State == EntityState.Detached)
            _db.Entry(product).State = EntityState.Modified;
    }

    public async Task<bool> TryDecreaseStockAsync(
        Guid productId, int quantity, CancellationToken ct = default)
        => await _db.Products
            .Where(x => x.Id == productId && x.IsActive && x.Stock >= quantity)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Stock, x => x.Stock - quantity)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow), ct) == 1;

    public Task IncreaseStockAsync(
        Guid productId, int quantity, CancellationToken ct = default)
        => _db.Products
            .Where(x => x.Id == productId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Stock, x => x.Stock + quantity)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow), ct);

    // ❌ HARD DELETE (ADMIN ONLY)
    public void Remove(Product product)
        => _db.Products.Remove(product);

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
