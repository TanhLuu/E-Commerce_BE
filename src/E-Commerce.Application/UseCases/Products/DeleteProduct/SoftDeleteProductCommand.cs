using MediatR;

namespace E_Commerce.Application.UseCases.Products.DeleteProduct;

public record SoftDeleteProductCommand(
    Guid ProductId,
    bool IsActive
) : IRequest;
