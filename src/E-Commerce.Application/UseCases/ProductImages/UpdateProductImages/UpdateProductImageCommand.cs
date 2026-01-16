using MediatR;

namespace E_Commerce.Application.UseCases.ProductImages.UpdateProductImages;

public record UpdateProductImageCommand(
    Guid ImageId,
    bool IsPrimary
) : IRequest;
