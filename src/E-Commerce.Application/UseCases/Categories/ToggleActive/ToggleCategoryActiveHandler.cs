using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Categories.ToggleActive;

public class ToggleCategoryActiveHandler
    : IRequestHandler<ToggleCategoryActiveCommand>
{
    private readonly ICategoryRepository _categoryRepo;
    private readonly IProductRepository _productRepo;

    public ToggleCategoryActiveHandler(
        ICategoryRepository categoryRepo,
        IProductRepository productRepo)
    {
        _categoryRepo = categoryRepo;
        _productRepo = productRepo;
    }

    public async Task Handle(
        ToggleCategoryActiveCommand request,
        CancellationToken ct)
    {
        var category = await _categoryRepo.GetByIdAsync(request.CategoryId)
            ?? throw new KeyNotFoundException("Category không tồn tại");

        category.IsActive = request.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        // ❌ TẮT CATEGORY → TẮT TOÀN BỘ PRODUCT
        if (!request.IsActive)
        {
            var products = await _productRepo
                .GetByCategoryIdAsync(category.Id);

            foreach (var product in products)
            {
                product.IsActive = false;
                product.UpdatedAt = DateTime.UtcNow;
                _productRepo.Update(product);
            }
        }

        _categoryRepo.Update(category);
        await _categoryRepo.SaveChangesAsync();
    }
}
