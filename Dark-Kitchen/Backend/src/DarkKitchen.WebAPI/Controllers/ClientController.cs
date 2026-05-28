using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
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

    [HttpGet("{id}/orders")]
    [AuthenticationFilter]
    [AuthorizationFilter(Permission.GetClientOrders)]
    public async Task<IActionResult> GetClientOrders(Guid id, [FromQuery] GetClientOrdersRequest request)
    {
        var currentUser = GetUserLogged();
        var response = await _userService.GetClientOrders(id, request, currentUser.Id);
        return Ok(response);
    }
}
