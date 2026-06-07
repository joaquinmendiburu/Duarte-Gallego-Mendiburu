using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/audit-logs")]
[AuthenticationFilter]
public class AuditLogsController(IAuditLogService auditLogService) : DarkKitchenControllerBase
{
    private readonly IAuditLogService _auditLogService = auditLogService;

    [HttpGet]
    [AuthorizationFilter(Permission.GetAuditLogs)]
    public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsRequest request)
    {
        var response = await _auditLogService.GetAuditLogs(request);
        return Ok(response);
    }
}
