using E_Commerce.Application.Models.ProductImage.CreateProductImage;
using E_Commerce.Application.UseCases.ProductImages.CreateProductImage;
using E_Commerce.Application.UseCases.ProductImages.DeleteProduct;
using E_Commerce.Application.UseCases.ProductImages.UpdateProductImages;
using E_Commerce.Application.UseCases.ProductImages.ViewProductImages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/product-images")]
[Authorize(Roles = "Admin,Staff")]
public class ProductImageController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductImageController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ================= CREATE =================

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductImageRequest request)
    {
        await _mediator.Send(
            new CreateProductImageCommand(request));

        return StatusCode(StatusCodes.Status201Created);
    }

    // ================= VIEW =================

    [AllowAnonymous]
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var result = await _mediator.Send(
            new ReadProductImagesQuery(productId));

        return Ok(result);
    }

    // ================= DELETE =================

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(
            new DeleteProductImageCommand(id));

        return NoContent();
    }

    // ================= UPDATE =================

    [HttpPatch("{id}/primary")]
    public async Task<IActionResult> UpdatePrimary(
        Guid id,
        [FromQuery] bool isPrimary)
    {
        await _mediator.Send(
            new UpdateProductImageCommand(id, isPrimary));

        return NoContent();
    }

}
