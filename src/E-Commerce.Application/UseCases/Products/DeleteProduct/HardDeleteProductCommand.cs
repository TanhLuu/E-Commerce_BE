using MediatR;

namespace E_Commerce.Application.UseCases.Products.DeleteProduct;

public record HardDeleteProductCommand(Guid ProductId) : IRequest;
