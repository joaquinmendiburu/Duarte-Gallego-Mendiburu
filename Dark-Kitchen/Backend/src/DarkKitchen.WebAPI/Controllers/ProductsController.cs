using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/products")]
[AuthenticationFilter]
public class ProductsController(IProductService productService) : DarkKitchenControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpPost]
    [ValidateProductImages]
    [AuthorizationFilter(Permission.CreateProduct)]
    public async Task<IActionResult> CreateProduct([FromForm] CreateProductRequest request, IReadOnlyList<IFormFile> images)
    {
        var streams = images.Select(i => i.OpenReadStream()).ToList();
        var response = await _productService.CreateProduct(request, streams);

        return CreatedAtAction(nameof(CreateProduct), new { id = response.Id }, response);
    }

    [HttpGet]
    [AuthorizationFilter(Permission.GetProducts)]
    public async Task<IActionResult> GetProducts([FromQuery] GetProductsRequest request)
    {
        var products = await _productService.GetProducts(request);
        return Ok(products);
    }

    [HttpPatch("{id}")]
    [ValidateProductImages]
    [AuthorizationFilter(Permission.EditProduct)]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromForm] UpdateProductRequest request, IReadOnlyList<IFormFile>? images)
    {
        var streams = images?.Select(i => i.OpenReadStream()).ToList();
        var response = await _productService.UpdateProduct(id, request, streams);
        return Ok(response);
    }

    [HttpGet("{id}/images/{index}")]
    [AuthorizationFilter(Permission.GetProductImage)]
    public async Task<IActionResult> GetProductImage(Guid id, int index)
    {
        var bytes = await _productService.GetProductImage(id, index);
        return File(bytes, "image/jpeg");
    }

    [HttpPost("imports")]
    [ValidateProductImages]
    [AuthorizationFilter(Permission.ImportProducts)]
    public async Task<IActionResult> ImportProducts(
        [FromForm] string importerName,
        [FromForm] IFormFile dataFile,
        [FromForm] IReadOnlyList<IFormFile>? images)
    {
        var result = await _productService.ImportProductsAsync(
            new ImportProductsRequest
            {
                ImporterName = importerName,
                DataFile = dataFile.OpenReadStream(),
                Images = images?.ToDictionary(i => i.FileName, i => i.OpenReadStream())
                         ?? new Dictionary<string, Stream>()
            });
        return Ok(result);
    }
}
