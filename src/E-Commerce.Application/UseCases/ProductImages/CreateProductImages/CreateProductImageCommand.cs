using MediatR;
using E_Commerce.Application.Models.ProductImage.CreateProductImage;

namespace E_Commerce.Application.UseCases.ProductImages.CreateProductImage;

public record CreateProductImageCommand(CreateProductImageRequest Request) : IRequest;
