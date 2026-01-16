using MediatR;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Categories.CreateCategory;

public class CreateCategoryHandler
    : IRequestHandler<CreateCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepo;

    public CreateCategoryHandler(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task Handle(
        CreateCategoryCommand request,
        CancellationToken ct)
    {
        // =====================================================
        // CHECK DUPLICATE NAME
        // =====================================================
        var exists = (await _categoryRepo.GetAllAsync())
            .Any(c => c.Name.ToLower() == request.Name.ToLower());

        if (exists)
            throw new InvalidOperationException(
                "Category đã tồn tại");

        // =====================================================
        // CREATE CATEGORY
        // =====================================================
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _categoryRepo.AddAsync(category);
        await _categoryRepo.SaveChangesAsync();
    }
}
