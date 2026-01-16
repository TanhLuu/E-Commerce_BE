using E_Commerce.Application.UseCases.ProductImages.DeleteProduct;
using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.ProductImages.DeleteProductImages;

public class DeleteProductImageHandler
    : IRequestHandler<DeleteProductImageCommand>
{
    private readonly IProductImageRepository _repo;

    public DeleteProductImageHandler(IProductImageRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(DeleteProductImageCommand request, CancellationToken ct)
    {
        var image = await _repo.FindByIdAsync(request.ImageId, ct)
            ?? throw new KeyNotFoundException("Image không tồn tại");

        var productImages = await _repo
            .GetByProductIdAsync(image.ProductId, ct);

        var isPrimary = image.IsPrimary;

        _repo.Remove(image);

        // 🔥 NẾU XÓA ẢNH PRIMARY → SET ẢNH KHÁC
        if (isPrimary)
        {
            var newPrimary = productImages
                .FirstOrDefault(x => x.Id != image.Id);

            if (newPrimary != null)
            {
                newPrimary.IsPrimary = true;
            }
        }

        await _repo.SaveChangesAsync(ct);
    }
}
