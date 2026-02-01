using E_Commerce.Application.Models.Categories;
using E_Commerce.Application.Models.Categories.CreateCategory;
using E_Commerce.Application.Models.Categories.ToggleActive;
using E_Commerce.Application.UseCases.Categories.CreateCategory;
using E_Commerce.Application.UseCases.Categories.DeleteCategory;
using E_Commerce.Application.UseCases.Categories.ReadCategory;
using E_Commerce.Application.UseCases.Categories.ToggleActive;
using E_Commerce.Application.UseCases.Categories.UpdateCategory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Admin / Staff – thấy tất cả category
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(
            new ReadAllCategoriesQuery());

        return Ok(result);
    }

    /// <summary>
    /// Customer – chỉ thấy category đang active
    /// </summary>
    [AllowAnonymous]
    [HttpGet("active")]
    public async Task<IActionResult> GetActiveCategories()
    {
        var result = await _mediator.Send(
            new ReadActiveCategoriesQuery());

        return Ok(result);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request)
    {
        try
        {
            await _mediator.Send(
                new CreateCategoryCommand(request.Name));

            return StatusCode(StatusCodes.Status201Created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateCategoryRequest request)
    {
        await _mediator.Send(new UpdateCategoryCommand(id, request.Name));
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _mediator.Send(
                new DeleteCategoryCommand(id));

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Enable / Disable category (soft delete)
    /// Disable category will also disable all related products
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpPatch("{id}/active")]
    public async Task<IActionResult> ToggleActive(
    Guid id,
    [FromQuery] bool isActive)
    {
        await _mediator.Send(
            new ToggleCategoryActiveCommand(id, isActive));

        return NoContent();
    }

}
