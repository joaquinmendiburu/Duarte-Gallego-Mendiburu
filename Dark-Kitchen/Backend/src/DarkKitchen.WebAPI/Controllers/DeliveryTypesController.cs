using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

// using DarkKitchen.WebAPI.Filters.Authentication;
namespace DarkKitchen.WebAPI.Controllers;

// [AuthenticationFilter]
[ApiController]
[Route("api/v1/delivery-types")]
public class DeliveryTypesController(IDeliveryTypeService deliveryTypeService) : DarkKitchenControllerBase
{
    private readonly IDeliveryTypeService _deliveryTypeService = deliveryTypeService;

    // [AuthorizationFilter(Permission.GetDeliveryTypes)]
    [HttpGet]
    public async Task<IActionResult> GetDeliveryTypes()
    {
        var response = await _deliveryTypeService.GetDeliveryTypes();
        return Ok(response);
    }

    [HttpPost]
    [AuthorizationFilter(Permission.CreateDeliveryType)]
    public async Task<IActionResult> CreateDeliveryType([FromBody] CreateDeliveryTypeRequest request)
    {
        var response = await _deliveryTypeService.CreateDeliveryType(request);
        return CreatedAtAction(nameof(CreateDeliveryType), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [AuthorizationFilter(Permission.EditDeliveryType)]
    public async Task<IActionResult> UpdateDeliveryType(
        Guid id,
        [FromBody] UpdateDeliveryTypeRequest request)
    {
        var response = await _deliveryTypeService.UpdateDeliveryType(id, request);
        return Ok(response);
    }
}
