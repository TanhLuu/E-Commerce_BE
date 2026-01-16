using MediatR;

namespace E_Commerce.Application.UseCases.Categories.CreateCategory;

public class CreateCategoryCommand : IRequest
{
    public string Name { get; }

    public CreateCategoryCommand(string name)
    {
        Name = name;
    }
}
