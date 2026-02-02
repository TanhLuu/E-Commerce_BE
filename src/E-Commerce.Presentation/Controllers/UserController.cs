using E_Commerce.Application.Models.Users.CreateUser;
using E_Commerce.Application.Models.Users.UpdateUser;
using E_Commerce.Application.UseCases.Users.CreateUser;
using E_Commerce.Application.UseCases.Users.ReadAllUser;
using E_Commerce.Application.UseCases.Users.ReadMyProfile;
using E_Commerce.Application.UseCases.Users.ToggleActive;
using E_Commerce.Application.UseCases.Users.UpdateUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // =====================================================
    // PUBLIC REGISTER → CUSTOMER
    // =====================================================

    /// <summary>
    /// Register new customer account.
    /// Password will be auto-generated and sent via email.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] CreateUserRequest request)
    {
        await _mediator.Send(
            new CreateUserCommand(
                creatorUserId: null,
                email: request.Email,
                fullName: request.FullName));

        return StatusCode(StatusCodes.Status201Created);
    }

    // =====================================================
    // ADMIN CREATE STAFF
    // =====================================================

    /// <summary>
    /// Admin creates staff account.
    /// Password will be auto-generated and sent via email.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("create-staff")]
    public async Task<IActionResult> CreateStaff(
    [FromBody] CreateUserRequest request)
    {
        try
        {
            var creatorId = Guid.Parse(
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            await _mediator.Send(
                new CreateUserCommand(
                    creatorId,
                    request.Email,
                    request.FullName));

            return StatusCode(StatusCodes.Status201Created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    /// <summary>
    /// Admin: see all users
    /// Staff: see only customers
    /// </summary>
    [Authorize(Roles = "Admin,Staff")]
    [HttpGet]
    public async Task<IActionResult> ReadAllUsers()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        var roleClaim = User.FindFirst("role");

        if (userIdClaim == null || roleClaim == null)
            return Unauthorized("Token không hợp lệ");

        var userId = Guid.Parse(userIdClaim.Value);
        var role = roleClaim.Value;

        var result = await _mediator.Send(
            new ReadAllUserQuery(userId, role));

        return Ok(result);
    }

    // =====================================================
    // UPDATE USER PROFILE (SELF ONLY)
    // =====================================================

    /// <summary>
    /// User updates their own profile (Email / FullName)
    /// Admin is NOT allowed
    /// </summary>
    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequest request)
    {
        var userId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var role = User.FindFirst("role")!.Value;

        await _mediator.Send(
            new UpdateProfileCommand(
                userId,
                role,
                request.Email,
                request.FullName));

        return NoContent();
    }

    // =====================================================
    // ADMIN ENABLE / DISABLE USER
    // =====================================================

    /// <summary>
    /// Admin bật / tắt trạng thái user (IsActive)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPatch("{userId}/active")]
    public async Task<IActionResult> ToggleActive(
        Guid userId,
        [FromQuery] bool isActive)
    {
        var adminId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _mediator.Send(
            new ToggleUserActiveCommand(
                adminId,
                userId,
                isActive));

        return NoContent();
    }


    /// <summary>
    /// Get my own profile
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            return Unauthorized("Token không hợp lệ");

        var userId = Guid.Parse(userIdClaim.Value);

        var result = await _mediator.Send(
            new ReadMyProfileQuery(userId));

        return Ok(result);
    }


}
