using MediatR;

namespace E_Commerce.Application.UseCases.Categories.UpdateCategory;

public class UpdateCategoryCommand : IRequest
{
    public Guid Id { get; }
    public string Name { get; }

    public UpdateCategoryCommand(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
