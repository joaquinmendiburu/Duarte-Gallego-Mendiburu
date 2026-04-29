using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(ISessionService sessionService) : DarkKitchenControllerBase
{
    private readonly ISessionService _sessionService = sessionService;

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var response = _sessionService.Login(request);
        return Ok(response);
    }

    [HttpPost("logout")]
    [AuthenticationFilter]
    [AuthorizationFilter(Permission.Logout)]
    public IActionResult Logout()
    {
        var token = (Guid)HttpContext.Items[Item.SessionToken]!;
        _sessionService.Logout(token);
        return Ok();
    }
}
