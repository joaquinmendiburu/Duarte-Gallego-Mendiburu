using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost]
    public async Task<IActionResult> CreateInternalUser([FromBody] CreateUserRequest request)
    {
        var response = await _userService.CreateInternalUser(request);
        return CreatedAtAction(nameof(CreateInternalUser), new { id = response.Id }, response);
    }
}