using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/delivery-types")]
[AuthenticationFilter]
public class DeliveryTypesController(IDeliveryTypeService deliveryTypeService) : DarkKitchenControllerBase
{
    private readonly IDeliveryTypeService _deliveryTypeService = deliveryTypeService;

    [HttpGet]
    [AuthorizationFilter(Permission.GetDeliveryTypes)]
    public async Task<IActionResult> GetDeliveryTypes()
    {
        var response = await _deliveryTypeService.GetDeliveryTypes();
        return Ok(response);
    }
}
