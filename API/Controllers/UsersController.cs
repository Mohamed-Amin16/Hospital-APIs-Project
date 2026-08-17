using Application.DTOs;
using Domain.Common;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize] 
[Route("api/[controller]")]
[ProducesResponseType(typeof(ApiResponse<UserProfileDto>), StatusCodes.Status200OK)]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly UserManager<User> _userManager;

    public UsersController(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetCurrentUserProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ApiResponse<object>("Unauthorized access.", 401));
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return NotFound(new ApiResponse<object>("User not found.", 404));
        }

        var userDto = new UserProfileDto
        {
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            BirthDate = user.BirthDate,
            Picture = user.Picture,
            PhoneNumber = user.PhoneNumber
        };

        return Ok(new ApiResponse<UserProfileDto>(userDto, "User profile retrieved successfully.", 200));
    }
}