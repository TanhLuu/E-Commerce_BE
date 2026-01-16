using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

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

    public Task<ProductImage?> FindByIdAsync(Guid id, CancellationToken ct = default)
    {
        return _db.ProductImages
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public Task<List<ProductImage>> GetByProductIdAsync(
        Guid productId,
        CancellationToken ct = default)
    {
        return _db.ProductImages
            .Where(x => x.ProductId == productId)
            .ToListAsync(ct);
    }

}
