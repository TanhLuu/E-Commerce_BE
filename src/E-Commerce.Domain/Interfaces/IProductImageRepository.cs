using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Interfaces;

public interface IProductImageRepository
{
    Task AddAsync(ProductImage image, CancellationToken ct = default);
    void Remove(ProductImage image);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
