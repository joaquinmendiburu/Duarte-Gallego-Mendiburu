using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/sessions")]
public class SessionController(ISessionService sessionService) : DarkKitchenControllerBase
{
    private readonly ISessionService _sessionService = sessionService;

    [HttpPost]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var response = _sessionService.Login(request);
        return CreatedAtAction(nameof(Login), response);
    }

    [HttpDelete]
    [AuthenticationFilter]
    [AuthorizationFilter(Permission.Logout)]
    public IActionResult Logout()
    {
        var token = (Guid)HttpContext.Items[Item.SessionToken]!;
        _sessionService.Logout(token);
        return NoContent();
    }
}
