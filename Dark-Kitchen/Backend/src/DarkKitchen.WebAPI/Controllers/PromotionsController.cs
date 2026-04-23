using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.Domain.Enums;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/promotions")]
[AuthenticationFilter]
public class PromotionsController(IPromotionService promotionService) : DarkKitchenControllerBase
{
    private readonly IPromotionService _promotionService = promotionService;

    [HttpPost]
    [AuthorizationFilter(Permission.CreatePromotion)]
    public async Task<IActionResult> CreatePromotion([FromBody] CreatePromotionRequest request)
    {
        var response = await _promotionService.CreatePromotion(request);
        return CreatedAtAction(nameof(CreatePromotion), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [AuthorizationFilter(Permission.EditPromotion)]
    public async Task<IActionResult> UpdatePromotion(
        Guid id,
        [FromBody] UpdatePromotionRequest request
    )
    {
        var response = await _promotionService.UpdatePromotion(id, request);
        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetPromotions([FromQuery] GetPromotionsRequest request)
    {
        var u = GetUserLogged();
        var r = await _promotionService.GetPromotions(request, u.Role == Roles.Admin);
        return Ok(r);
    }
}
