using MediatR;

namespace E_Commerce.Application.UseCases.ProductImages.DeleteProduct;

public record DeleteProductImageCommand(Guid ImageId) : IRequest;
