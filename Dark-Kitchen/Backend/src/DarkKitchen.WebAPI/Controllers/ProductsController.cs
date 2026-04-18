using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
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
        try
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
        catch (ValidationException ex)
        {
            return BadRequest(new { type = "VALIDATION_ERROR", message = ex.Message });
        }
        catch (EntityAlreadyExistsException ex)
        {
            return Conflict(new { type = "DUPLICATE_CODE", message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }
}
