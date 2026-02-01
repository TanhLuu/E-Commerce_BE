using MediatR;
using E_Commerce.Application.Models.Products.UpdateProduct;

namespace E_Commerce.Application.UseCases.Products.UpdateProduct;

public record UpdateProductCommand(
    Guid ProductId,
    UpdateProductRequest Request
) : IRequest;
