using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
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
        try
        {
            var response = await _clientService.CreateClient(request);
            return CreatedAtAction(nameof(CreateNewClient), new { firstName = response.FirstName }, response);
        }
        catch(ValidationException ex)
        {
            return BadRequest(new { type = "VALIDATION_ERROR", message = ex.Message });
        }
        catch(EntityAlreadyExistsException)
        {
            return Conflict(new { type = "DUPLICATE_EMAIL", message = $"El email {request.Email} ya está registrado" });
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }
}
