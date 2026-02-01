using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();              // Admin / Staff
    Task<IEnumerable<Category>> GetActiveAsync();           // Customer

    Task<Category?> GetByIdAsync(Guid id);
    Task<bool> ExistsByNameAsync(string name);

    Task AddAsync(Category category);
    void Update(Category category);
    void Remove(Category category);

    Task<int> SaveChangesAsync();
}

