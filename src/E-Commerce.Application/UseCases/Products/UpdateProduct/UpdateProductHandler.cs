using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Products.UpdateProduct;

public class UpdateProductHandler
    : IRequestHandler<UpdateProductCommand>
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public UpdateProductHandler(
        IProductRepository productRepo,
        ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task Handle(
        UpdateProductCommand request,
        CancellationToken ct)
    {
        if (request.Request == null)
            throw new InvalidOperationException("Dữ liệu cập nhật không hợp lệ");

        var product = await _productRepo.GetByIdAsync(request.ProductId)
            ?? throw new KeyNotFoundException("Product không tồn tại");

        var hasChange = false;

        if (request.Request.Name != null)
        {
            product.Name = request.Request.Name;
            hasChange = true;
        }

        if (request.Request.Description != null)
        {
            product.Description = request.Request.Description;
            hasChange = true;
        }

        if (request.Request.Price.HasValue)
        {
            product.Price = request.Request.Price.Value;
            hasChange = true;
        }

        if (request.Request.Stock.HasValue)
        {
            product.Stock = request.Request.Stock.Value;
            hasChange = true;
        }

        if (request.Request.CategoryId.HasValue)
        {
            var newCategory = await _categoryRepo
                .GetByIdAsync(request.Request.CategoryId.Value)
                ?? throw new KeyNotFoundException("Category không tồn tại");

            if (!newCategory.IsActive)
                throw new InvalidOperationException(
                    "Không thể chuyển sản phẩm sang Category đang bị tắt");

            product.CategoryId = newCategory.Id;
            hasChange = true;
        }

        if (!hasChange)
            throw new InvalidOperationException("Không có dữ liệu nào để cập nhật");

        product.UpdatedAt = DateTime.UtcNow;

        _productRepo.Update(product);
        await _productRepo.SaveChangesAsync();
    }
}
