using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.ProductImages.UpdateProductImages;

public class UpdateProductImageHandler
    : IRequestHandler<UpdateProductImageCommand>
{
    private readonly IProductImageRepository _repo;

    public UpdateProductImageHandler(IProductImageRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(UpdateProductImageCommand request, CancellationToken ct)
    {
        var image = await _repo.FindByIdAsync(request.ImageId, ct)
            ?? throw new KeyNotFoundException("Image không tồn tại");

        var images = await _repo
            .GetByProductIdAsync(image.ProductId, ct);

        if (request.IsPrimary)
        {
            // 🔥 SET PRIMARY → BỎ PRIMARY TẤT CẢ ẢNH KHÁC
            foreach (var img in images)
                img.IsPrimary = false;

            image.IsPrimary = true;
        }
        else
        {
            // ❌ KHÔNG CHO BỎ PRIMARY NẾU CHỈ CÓ 1 PRIMARY
            var primaryCount = images.Count(x => x.IsPrimary);

            if (image.IsPrimary && primaryCount == 1)
                throw new InvalidOperationException(
                    "Product phải có ít nhất 1 ảnh primary");

            image.IsPrimary = false;
        }

        await _repo.SaveChangesAsync(ct);
    }
}
