using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpPost]
    [ValidateProductImages]
    public async Task<IActionResult> CreateProduct([FromForm] CreateProductRequest request, IReadOnlyList<IFormFile> images)
    {
        try
        {
            var streams = images.Select(i => i.OpenReadStream()).ToList();
            var response = await _productService.CreateProduct(request, streams);

            return CreatedAtAction(nameof(CreateProduct), new { id = response.Id }, response);
        }
        catch(ValidationException ex)
        {
            return BadRequest(new { type = "VALIDATION_ERROR", message = ex.Message });
        }
        catch(EntityAlreadyExistsException ex)
        {
            return Conflict(new { type = "DUPLICATE_CODE", message = ex.Message });
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] GetProductsRequest request)
    {
        try
        {
            var products = await _productService.GetProducts(request);
            return Ok(products);
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }

    [HttpPatch("{id}")]
    [ValidateProductImages]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromForm] UpdateProductRequest request, IReadOnlyList<IFormFile>? images)
    {
        try
        {
            var streams = images?.Select(i => i.OpenReadStream()).ToList();
            var response = await _productService.UpdateProduct(id, request, streams);
            return Ok(response);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { type = "VALIDATION_ERROR", message = ex.Message });
        }
        catch (EntityAlreadyExistsException ex)
        {
            return Conflict(new { type = "DUPLICATE_CODE", message = ex.Message });
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(new { type = "NOT_FOUND", message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }

    [HttpGet("{id}/images/{index}")]
    public async Task<IActionResult> GetProductImage(Guid id, int index)
    {
        try
        {
            var bytes = await _productService.GetProductImage(id, index);
            return File(bytes, "image/jpeg");
        }
        catch(EntityNotFoundException ex)
        {
            return NotFound(new { type = "NOT_FOUND", message = ex.Message });
        }
        catch(Exception)
        {
            return StatusCode(500, new { type = "INTERNAL_ERROR", message = "Ocurrió un error inesperado" });
        }
    }
}
