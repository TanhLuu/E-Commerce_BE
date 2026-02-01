using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Categories.ViewCategory;

namespace E_Commerce.Application.UseCases.Categories.ReadCategory;

public class ReadAllCategoriesHandler
    : IRequestHandler<ReadAllCategoriesQuery, List<CategoryResponse>>
{
    private readonly ICategoryRepository _categoryRepo;

    public ReadAllCategoriesHandler(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<List<CategoryResponse>> Handle(
        ReadAllCategoriesQuery request,
        CancellationToken ct)
    {
        var categories = await _categoryRepo.GetAllAsync();

        return categories
            .Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                IsActive = c.IsActive
            })
            .ToList();
    }
}
