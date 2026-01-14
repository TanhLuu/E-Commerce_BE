using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;

namespace E_Commerce.Infrastructure.Repositories;

public class ProductImageRepository : IProductImageRepository
{
    private readonly AppDbContext _db;

    public ProductImageRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(ProductImage image, CancellationToken ct = default)
    {
        await _db.ProductImages.AddAsync(image, ct);
    }

    public void Remove(ProductImage image)
    {
        _db.ProductImages.Remove(image);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}
