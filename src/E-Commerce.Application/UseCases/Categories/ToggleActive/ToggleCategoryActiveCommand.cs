using MediatR;

namespace E_Commerce.Application.UseCases.Categories.ToggleActive;

public class ToggleCategoryActiveCommand : IRequest
{
    public Guid CategoryId { get; }
    public bool IsActive { get; }

    public ToggleCategoryActiveCommand(Guid categoryId, bool isActive)
    {
        CategoryId = categoryId;
        IsActive = isActive;
    }
}
