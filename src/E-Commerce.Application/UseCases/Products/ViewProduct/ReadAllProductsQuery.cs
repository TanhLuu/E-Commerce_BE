using MediatR;

namespace E_Commerce.Application.UseCases.Products.ViewProduct;

public record ReadAllProductsQuery(string Role) : IRequest<object>;
