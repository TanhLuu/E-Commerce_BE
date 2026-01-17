using MediatR;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Application.Models.Categories.ViewCategory;

namespace E_Commerce.Application.UseCases.Categories.ReadCategory;

public class ReadActiveCategoriesHandler
    : IRequestHandler<ReadActiveCategoriesQuery, List<CategoryResponse>>
{
    private readonly ICategoryRepository _categoryRepo;

    public ReadActiveCategoriesHandler(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<List<CategoryResponse>> Handle(
        ReadActiveCategoriesQuery request,
        CancellationToken ct)
    {
        var categories = await _categoryRepo.GetActiveAsync();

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
