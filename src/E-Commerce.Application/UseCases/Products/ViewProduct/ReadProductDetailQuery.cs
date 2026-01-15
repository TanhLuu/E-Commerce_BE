using MediatR;
using E_Commerce.Application.Models.Products.ViewProduct;

namespace E_Commerce.Application.UseCases.Products.ViewProduct;

public record ReadProductDetailQuery(Guid ProductId)
    : IRequest<ProductDetailResponse>;
