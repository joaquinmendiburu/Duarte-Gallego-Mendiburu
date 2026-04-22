using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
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
        try
        {
            var response = await _userService.CreateInternalUser(request);
            return CreatedAtAction(nameof(CreateInternalUser), new { id = response.Id }, response);
        }
        catch(ValidationException ex)
        {
            return BadRequest(new { type = "VALIDATION_ERROR", message = ex.Message });
        }
        catch(EntityAlreadyExistsException ex)
        {
            return Conflict(new { type = "DUPLICATE_EMAIL", message = ex.Message });
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] string[]? roles = null,
        [FromQuery] string? firstName = null,
        [FromQuery] string? lastName = null)
    {
        try
        {
            var response = await _userService.GetAllUsers(roles, firstName, lastName);
            return Ok(response);
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var response = await _userService.UpdateUser(id, request);
            return Ok(response);
        }
        catch(ValidationException ex)
        {
            return BadRequest(new { type = "VALIDATION_ERROR", message = ex.Message });
        }
        catch(EntityNotFoundException)
        {
            return NotFound(new { type = "NOT_FOUND", message = "No se encontró el recurso solicitado" });
        }
        catch(EntityAlreadyExistsException)
        {
            return Conflict(new { type = "DUPLICATE_EMAIL", message = $"El email {request.Email} ya está registrado por otro usuario" });
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        try
        {
            await _userService.DeleteUser(id);
            return NoContent();
        }
        catch(EntityNotFoundException)
        {
            return NotFound(new { type = "NOT_FOUND", message = "No se encontró el recurso solicitado" });
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado. Intente nuevamente más tarde" });
        }
    }
}
