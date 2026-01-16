using E_Commerce.Application.Models.ProductImage.ViewProductImage;
using MediatR;

namespace E_Commerce.Application.UseCases.ProductImages.ViewProductImages;

public record ReadProductImagesQuery(Guid ProductId)
    : IRequest<IEnumerable<ProductImageResponse>>;
