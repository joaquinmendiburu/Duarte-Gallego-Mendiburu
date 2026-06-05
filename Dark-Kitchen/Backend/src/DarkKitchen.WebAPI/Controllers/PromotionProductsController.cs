using DarkKitchen.Application.DTOs.PromotionProduct.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/promotion-products")]
[AuthenticationFilter]
public class PromotionProductsController(IPromotionProductService promotionProductService) : DarkKitchenControllerBase
{
    private readonly IPromotionProductService _promotionProductService = promotionProductService;

    [HttpPost]
    [AuthorizationFilter(Permission.AssociateProductToPromotion)]
    public async Task<IActionResult> AssociateProduct([FromBody] CreatePromotionProductRequest request)
    {
        var response = await _promotionProductService.AssociateAsync(request);
        return CreatedAtAction(nameof(AssociateProduct), new { id = response.Id }, response);
    }

    [HttpDelete("{id}")]
    [AuthorizationFilter(Permission.DisassociateProductFromPromotion)]
    public async Task<IActionResult> DisassociateProduct(Guid id)
    {
        await _promotionProductService.DisassociateAsync(id);
        return NoContent();
    }
}
