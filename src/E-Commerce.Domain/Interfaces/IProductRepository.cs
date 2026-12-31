using E_Commerce.Domain.Entities;

public interface IProductRepository
{
    // Admin / Staff
    Task<IEnumerable<Product>> GetAllAsync();

    // Customer
    Task<IEnumerable<Product>> GetAllActiveAsync();

    Task<Product?> GetByIdAsync(Guid id);
    Task<Product?> GetActiveByIdAsync(Guid id);

    Task<IEnumerable<Product>> GetByCategoryIdAsync(Guid categoryId);

    Task AddAsync(Product product);
    void Update(Product product);

    /// <summary>Atomically takes stock; returns false when not enough is left.</summary>
    Task<bool> TryDecreaseStockAsync(Guid productId, int quantity, CancellationToken ct = default);
    Task IncreaseStockAsync(Guid productId, int quantity, CancellationToken ct = default);

    // Hard delete
    void Remove(Product product);

    Task<int> SaveChangesAsync();
}
