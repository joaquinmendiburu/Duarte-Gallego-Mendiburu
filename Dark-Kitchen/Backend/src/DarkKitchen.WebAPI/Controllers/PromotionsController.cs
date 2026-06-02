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
        var response = await _promotionService.CreatePromotion(request, GetUserLogged());
        return CreatedAtAction(nameof(CreatePromotion), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    [AuthorizationFilter(Permission.EditPromotion)]
    public async Task<IActionResult> UpdatePromotion(
        Guid id,
        [FromBody] UpdatePromotionRequest request)
    {
        var response = await _promotionService.UpdatePromotion(id, request, GetUserLogged());
        return Ok(response);
    }

    [HttpPost("{id}/products")]
    [AuthorizationFilter(Permission.AssociateProductToPromotion)]
    public async Task<IActionResult> AssociateProduct(Guid id, [FromBody] AssociateProductRequest request)
    {
        var response = await _promotionService.AssociateProduct(id, request);
        return Ok(response);
    }

    [HttpDelete("{id}/products/{productId}")]
    [AuthorizationFilter(Permission.DisassociateProductFromPromotion)]
    public async Task<IActionResult> DisassociateProduct(Guid id, Guid productId)
    {
        await _promotionService.DisassociateProduct(id, productId);
        return NoContent();
    }

    [HttpGet]
    [AuthorizationFilter(Permission.GetPromotions)]
    public async Task<IActionResult> GetPromotions([FromQuery] GetPromotionsRequest request)
    {
        var user = GetUserLogged();
        var promotions = await _promotionService.GetPromotions(request, user.Role == Roles.Admin);
        return Ok(promotions);
    }
}
