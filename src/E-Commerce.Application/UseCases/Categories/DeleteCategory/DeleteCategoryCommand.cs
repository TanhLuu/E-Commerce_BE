using MediatR;

namespace E_Commerce.Application.UseCases.Categories.DeleteCategory;

public class DeleteCategoryCommand : IRequest
{
    public Guid CategoryId { get; }

    public DeleteCategoryCommand(Guid categoryId)
    {
        CategoryId = categoryId;
    }
}
