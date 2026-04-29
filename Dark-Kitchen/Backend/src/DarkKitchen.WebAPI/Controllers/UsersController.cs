using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/users")]
[AuthenticationFilter]
public class UsersController(IUserService userService) : DarkKitchenControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost]
    [AuthorizationFilter(Permission.CreateUser)]
    public async Task<IActionResult> CreateInternalUser([FromBody] CreateUserRequest request)
    {
        var response = await _userService.CreateInternalUser(request);
        return CreatedAtAction(nameof(CreateInternalUser), new { id = response.Id }, response);
    }

    [HttpGet]
    [AuthorizationFilter(Permission.GetUsers)]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] string[]? roles = null,
        [FromQuery] string? firstName = null,
        [FromQuery] string? lastName = null)
    {
        var response = await _userService.GetAllUsers(roles, firstName, lastName);
        return Ok(response);
    }

    [HttpPatch("{id}")]
    [AuthorizationFilter(Permission.EditUser)]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        var currentUserId = GetUserLogged().Id;
        var response = await _userService.UpdateUser(id, request, currentUserId);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    [AuthorizationFilter(Permission.DeleteUser)]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var currentUserId = GetUserLogged().Id;
        await _userService.DeleteUser(id, currentUserId);
        return NoContent();
    }
}
