using MediatR;
using E_Commerce.Application.Models.Categories.ViewCategory;

namespace E_Commerce.Application.UseCases.Categories.ReadCategory;

public class ReadAllCategoriesQuery
    : IRequest<List<CategoryResponse>>
{
}
