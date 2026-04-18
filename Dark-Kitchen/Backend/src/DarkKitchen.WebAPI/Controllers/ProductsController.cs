using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductsController(IProductService productService, IImageStorage imageStorage) : ControllerBase
{
    private readonly IProductService _productService = productService;
    private readonly IImageStorage _imageStorage = imageStorage;

    [HttpPost]

    public async Task<IActionResult> CreateProduct([FromForm] CreateProductRequest request, IReadOnlyList<IFormFile> images)
    {
        var productId = Guid.NewGuid();
        var imagePaths = new List<string>();

        for (var i = 0; i < images.Count; i++)
        {
            var path = await _imageStorage.SaveAsync(productId, i + 1, images[i].OpenReadStream());
            imagePaths.Add(path);
        }

        var response = await _productService.CreateProductAsync(request, imagePaths);

        return CreatedAtAction(nameof(CreateProduct), new { id = response.Id }, response);
    }
}
