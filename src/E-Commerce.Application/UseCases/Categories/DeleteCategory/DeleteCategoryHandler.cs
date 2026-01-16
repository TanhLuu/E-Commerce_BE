using MediatR;
using E_Commerce.Domain.Interfaces;

namespace E_Commerce.Application.UseCases.Categories.DeleteCategory;

public class DeleteCategoryHandler
    : IRequestHandler<DeleteCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepo;

    public DeleteCategoryHandler(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken ct)
    {
        var category = await _categoryRepo
            .GetByIdAsync(request.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Category không tồn tại");

        _categoryRepo.Remove(category);
        await _categoryRepo.SaveChangesAsync();
    }
}
