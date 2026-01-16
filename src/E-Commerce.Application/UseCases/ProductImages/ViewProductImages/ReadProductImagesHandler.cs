using E_Commerce.Application.Models.ProductImage.ViewProductImage;
using E_Commerce.Application.UseCases.ProductImages.ViewProductImages;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.ProductImages.ViewProductImages;

public class ReadProductImagesHandler
    : IRequestHandler<ReadProductImagesQuery, IEnumerable<ProductImageResponse>>
{
    private readonly IProductRepository _repo;

    public ReadProductImagesHandler(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<ProductImageResponse>> Handle(
        ReadProductImagesQuery request,
        CancellationToken ct)
    {
        var product = await _repo.GetByIdAsync(request.ProductId)
            ?? throw new KeyNotFoundException("Product không tồn tại");

        return product.Images.Select(x => new ProductImageResponse
        {
            Id = x.Id,
            ImageUrl = x.ImageUrl,
            IsPrimary = x.IsPrimary
        });
    }
}
