using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/importers")]
[AuthenticationFilter]
public class ImportersController(IImporterService importerService) : DarkKitchenControllerBase
{
    private readonly IImporterService _importerService = importerService;

    [HttpGet]
    [AuthorizationFilter(Permission.GetImporters)]
    public IActionResult GetImporters()
    {
        return Ok(_importerService.GetImporters());
    }
}
