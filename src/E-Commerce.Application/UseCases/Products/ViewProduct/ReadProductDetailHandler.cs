using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Products.ViewProduct;

namespace E_Commerce.Application.UseCases.Products.ViewProduct;

public class ReadProductDetailHandler
    : IRequestHandler<ReadProductDetailQuery, ProductDetailResponse>
{
    private readonly IProductRepository _repo;

    public ReadProductDetailHandler(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<ProductDetailResponse> Handle(
        ReadProductDetailQuery request,
        CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(request.ProductId)
            ?? throw new KeyNotFoundException("Product không tồn tại");

        return new ProductDetailResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            IsActive = product.IsActive,
            CategoryName = product.Category.Name,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
