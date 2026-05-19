using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/importers")]
[AuthenticationFilter]
public class ImportersController(IImporterService importerService) : DarkKitchenControllerBase
{
    private readonly IImporterService _importerService = importerService;

    [HttpGet]
    public IActionResult GetImporters()
    {
        var service = _importerService;
        throw new NotImplementedException();
    }
}
