using MediatR;

namespace E_Commerce.Application.UseCases.Products.CreateProduct;

public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    Guid CategoryId
) : IRequest;
