using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;
    public CategoryRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Category>> GetAllAsync()
        => await _db.Categories.ToListAsync();

    public Task<Category?> GetByIdAsync(Guid id)
        => _db.Categories.FindAsync(id).AsTask();

    public async Task AddAsync(Category category)
        => await _db.Categories.AddAsync(category);

    public void Update(Category category)
        => _db.Categories.Update(category);

    public void Remove(Category category)
        => _db.Categories.Remove(category);

    public Task<int> SaveChangesAsync()
        => _db.SaveChangesAsync();
}
