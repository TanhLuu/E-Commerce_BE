using E_Commerce.Application.UseCases.ProductImages.CreateProductImage;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.ProductImages.CreateProductImage;

public class CreateProductImageHandler
    : IRequestHandler<CreateProductImageCommand>
{
    private readonly IProductRepository _productRepo;
    private readonly IProductImageRepository _imageRepo;

    public CreateProductImageHandler(
        IProductRepository productRepo,
        IProductImageRepository imageRepo)
    {
        _productRepo = productRepo;
        _imageRepo = imageRepo;
    }

    public async Task Handle(CreateProductImageCommand request, CancellationToken ct)
    {
        var product = await _productRepo.GetByIdAsync(request.Request.ProductId)
            ?? throw new KeyNotFoundException("Product không tồn tại");

        // Nếu là ảnh chính → bỏ primary cũ
        if (request.Request.IsPrimary)
        {
            foreach (var img in product.Images)
            {
                img.IsPrimary = false;
            }
        }

        var image = new ProductImage
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ImageUrl = request.Request.ImageUrl,
            IsPrimary = request.Request.IsPrimary
        };

        await _imageRepo.AddAsync(image, ct);
        await _imageRepo.SaveChangesAsync(ct);
    }
}
