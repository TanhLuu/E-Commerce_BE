using E_Commerce.Domain.Interfaces;
using MediatR;

namespace E_Commerce.Application.UseCases.Categories.UpdateCategory;

public class UpdateCategoryHandler
    : IRequestHandler<UpdateCategoryCommand>
{
    private readonly ICategoryRepository _repo;

    public UpdateCategoryHandler(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public async Task Handle(UpdateCategoryCommand request, CancellationToken ct)
    {
        var category = await _repo.GetByIdAsync(request.Id)
            ?? throw new InvalidOperationException("Category not found");

        category.Name = request.Name;
        category.UpdatedAt = DateTime.UtcNow;

        _repo.Update(category);
        await _repo.SaveChangesAsync();
    }
}
