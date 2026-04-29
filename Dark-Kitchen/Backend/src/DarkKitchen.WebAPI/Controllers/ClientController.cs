using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/clients")]
public class ClientsController(IUserService userService) : DarkKitchenControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost]
    public async Task<IActionResult> CreateNewClient([FromBody] CreateUserRequest request)
    {
        var response = await _userService.CreateClient(request);
        return CreatedAtAction(nameof(CreateNewClient), new { firstName = response.FirstName }, response);
    }
}
