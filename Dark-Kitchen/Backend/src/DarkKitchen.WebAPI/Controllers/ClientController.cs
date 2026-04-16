using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/clients")]
public class ClientsController(IClientService clientService) : ControllerBase
{
    private readonly IClientService _clientService = clientService;

    [HttpPost]
    public async Task<IActionResult> CreateNewClient([FromBody] CreateClientRequest request)
    {
        var response = await _clientService.CreateClientAsync(request);
        return CreatedAtAction(nameof(CreateNewClient), new { firstName = response.FirstName }, response);
    }
}