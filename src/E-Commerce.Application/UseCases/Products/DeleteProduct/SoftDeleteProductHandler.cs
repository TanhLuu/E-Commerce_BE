using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Products.DeleteProduct;

public class SoftDeleteProductHandler
    : IRequestHandler<SoftDeleteProductCommand>
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public SoftDeleteProductHandler(
        IProductRepository productRepo,
        ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task Handle(
        SoftDeleteProductCommand request,
        CancellationToken ct)
    {
        var product = await _productRepo.GetByIdAsync(request.ProductId)
            ?? throw new NotFoundException("Product không tồn tại");

        // ❌ BẬT product → phải check category
        if (request.IsActive)
        {
            var category = await _categoryRepo.GetByIdAsync(product.CategoryId)
                ?? throw new NotFoundException("Category không tồn tại");

            if (!category.IsActive)
                throw new ConflictException(
                    "Không thể bật sản phẩm khi Category đang bị tắt");
        }

        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        _productRepo.Update(product);
        await _productRepo.SaveChangesAsync();
    }
}
