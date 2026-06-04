using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/product-images")]
[AuthenticationFilter]
public class ProductImagesController(IProductImageService productImageService) : DarkKitchenControllerBase
{
    private readonly IProductImageService _productImageService = productImageService;

    [HttpGet("{imageId}")]
    [AuthorizationFilter(Permission.GetProductImage)]
    public async Task<IActionResult> GetProductImage(Guid imageId)
    {
        var bytes = await _productImageService.GetProductImage(imageId);
        return File(bytes, "image/jpeg");
    }
}
