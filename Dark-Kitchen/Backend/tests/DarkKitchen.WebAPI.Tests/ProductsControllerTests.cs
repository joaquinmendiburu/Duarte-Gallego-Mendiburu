using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests;

[TestClass]
public class ProductsControllerTests
{
    private Mock<IProductService> _productServiceMock = null!;
    private Mock<IImageStorage> _imageStorageMock = null!;
    private ProductsController _controller = null!;
    private CreateProductRequest _validRequest = null!;
    private IReadOnlyList<IFormFile> _validImages = null!;

    [TestInitialize]
    public void Setup()
    {
        _productServiceMock = new Mock<IProductService>();
        _imageStorageMock = new Mock<IImageStorage>();
        _controller = new ProductsController(_productServiceMock.Object, _imageStorageMock.Object);

        var imageMock = new Mock<IFormFile>();
        imageMock.Setup(f => f.Length).Returns(1024);
        imageMock.Setup(f => f.ContentType).Returns("image/jpeg");
        imageMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream());

        _validImages = [imageMock.Object];

        _validRequest = new CreateProductRequest
        {
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true
        };
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        _imageStorageMock
            .Setup(s => s.SaveAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ReturnsAsync("storage/products/some-id/1.jpg");

        var expectedResponse = new ProductResponse
        {
            Id = Guid.NewGuid(),
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true,
            ImageUrls = ["/api/v1/products/some-id/images/1"]
        };

        _productServiceMock
            .Setup(s => s.CreateProductAsync(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<string>>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }

    [TestMethod]
    public async Task Post_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        _imageStorageMock
            .Setup(s => s.SaveAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        var serverError = (ObjectResult)result;
        Assert.AreEqual(500, serverError.StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenValidationFails_ShouldReturnBadRequest()
    {
        _imageStorageMock
            .Setup(s => s.SaveAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ReturnsAsync("storage/products/some-id/1.jpg");

        _productServiceMock
            .Setup(s => s.CreateProductAsync(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<string>>()))
            .ThrowsAsync(new ValidationException("code", "El código es inválido"));

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        Assert.AreEqual(400, ((BadRequestObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenDuplicateCode_ShouldReturnConflict()
    {
        _imageStorageMock
            .Setup(s => s.SaveAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ReturnsAsync("storage/products/some-id/1.jpg");

        _productServiceMock
            .Setup(s => s.CreateProductAsync(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<string>>()))
            .ThrowsAsync(new EntityAlreadyExistsException("Product", "Code 'BURG001'"));

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        Assert.AreEqual(409, ((ConflictObjectResult)result).StatusCode);
    }
}
