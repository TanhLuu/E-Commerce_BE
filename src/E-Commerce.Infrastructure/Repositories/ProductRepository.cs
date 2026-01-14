using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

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

    public async Task<IEnumerable<Product>> GetByCategoryIdAsync(Guid categoryId)
        => await _db.Products.Where(x => x.CategoryId == categoryId).ToListAsync();

    public async Task AddAsync(Product product)
        => await _db.Products.AddAsync(product);

    public void Update(Product product)
        => _db.Products.Update(product);

    public void Remove(Product product)
        => _db.Products.Remove(product);

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
