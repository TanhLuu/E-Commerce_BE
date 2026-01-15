using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Application.Models.Products.CreateProduct;
using E_Commerce.Application.Models.Products.UpdateProduct;
using E_Commerce.Application.UseCases.Products.CreateProduct;
using E_Commerce.Application.UseCases.Products.UpdateProduct;
using E_Commerce.Application.UseCases.Products.ViewProduct;
using E_Commerce.Application.UseCases.Products.DeleteProduct;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ================= VIEW =================

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var role = User.Identity?.IsAuthenticated == true
            ? User.FindFirst("role")?.Value ?? "Customer"
            : "Customer";

        var result = await _mediator.Send(
            new ReadAllProductsQuery(role));

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(Guid id)
    {
        var result = await _mediator.Send(
            new ReadProductDetailQuery(id));

        return Ok(result);
    }

    // ================= CREATE =================

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request)
    {
        await _mediator.Send(new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price,
            request.Stock,
            request.CategoryId));

        return StatusCode(StatusCodes.Status201Created);
    }

    // ================= UPDATE =================

    [Authorize(Roles = "Admin,Staff")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductRequest request)
    {
        await _mediator.Send(
            new UpdateProductCommand(id, request));

        return NoContent();
    }

    // ================= SOFT DELETE =================

    [Authorize(Roles = "Admin,Staff")]
    [HttpPatch("{id}/active")]
    public async Task<IActionResult> ToggleActive(
        Guid id,
        [FromQuery] bool isActive)
    {
        await _mediator.Send(
            new SoftDeleteProductCommand(id, isActive));

        return NoContent();
    }

    // ================= HARD DELETE =================

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> HardDelete(Guid id)
    {
        await _mediator.Send(
            new HardDeleteProductCommand(id));

        return NoContent();
    }
}
