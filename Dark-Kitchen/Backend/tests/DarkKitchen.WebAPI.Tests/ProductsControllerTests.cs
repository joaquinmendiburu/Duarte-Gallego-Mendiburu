using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests;

[TestClass]
public class ProductsControllerTests
{
    private Mock<IProductService> _productServiceMock = null!;
    private ProductsController _controller = null!;
    private CreateProductRequest _validRequest = null!;
    private IReadOnlyList<IFormFile> _validImages = null!;

    [TestInitialize]
    public void Setup()
    {
        _productServiceMock = new Mock<IProductService>();
        _controller = new ProductsController(_productServiceMock.Object);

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
            .Setup(s => s.CreateProduct(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<Stream>>()))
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
        _productServiceMock
            .Setup(s => s.CreateProduct(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<Stream>>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        var serverError = (ObjectResult)result;
        Assert.AreEqual(500, serverError.StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenValidationFails_ShouldReturnBadRequest()
    {
        _productServiceMock
            .Setup(s => s.CreateProduct(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<Stream>>()))
            .ThrowsAsync(new ValidationException("code", "El código es inválido"));

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        Assert.AreEqual(400, ((BadRequestObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenDuplicateCode_ShouldReturnConflict()
    {
        _productServiceMock
            .Setup(s => s.CreateProduct(It.IsAny<CreateProductRequest>(), It.IsAny<IReadOnlyList<Stream>>()))
            .ThrowsAsync(new EntityAlreadyExistsException("Product", "Code 'BURG001'"));

        var result = await _controller.CreateProduct(_validRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        Assert.AreEqual(409, ((ConflictObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductImageExists_ShouldReturnOk()
    {
        var productId = Guid.NewGuid();
        var imageBytes = new byte[] { 1, 2, 3 };

        _productServiceMock
            .Setup(s => s.GetProductImage(productId, 1))
            .ReturnsAsync(imageBytes);

        var result = await _controller.GetProductImage(productId, 1);

        Assert.IsInstanceOfType(result, typeof(FileContentResult));
        var fileResult = (FileContentResult)result;
        Assert.AreEqual("image/jpeg", fileResult.ContentType);
        Assert.AreEqual(imageBytes, fileResult.FileContents);
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductNotFound_ShouldReturnNotFound()
    {
        var productId = Guid.NewGuid();

        _productServiceMock
            .Setup(s => s.GetProductImage(productId, 1))
            .ThrowsAsync(new EntityNotFoundException("ProductImage", productId.ToString()));

        var result = await _controller.GetProductImage(productId, 1);

        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
        Assert.AreEqual(404, ((NotFoundObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task GetProductImage_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        var productId = Guid.NewGuid();

        _productServiceMock
            .Setup(s => s.GetProductImage(productId, 1))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.GetProductImage(productId, 1);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task GetProducts_WhenCalled_ShouldReturnOk()
    {
        var expectedProducts = new List<ProductResponse>
        {
            new() { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL" }
        };

        _productServiceMock
            .Setup(s => s.GetProducts(It.IsAny<GetProductsRequest>()))
            .ReturnsAsync(expectedProducts);

        var result = await _controller.GetProducts(new GetProductsRequest());

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        Assert.AreEqual(200, ((OkObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task GetProducts_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        _productServiceMock
            .Setup(s => s.GetProducts(It.IsAny<GetProductsRequest>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.GetProducts(new GetProductsRequest());

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenValidRequest_ShouldReturnOk()
    {
        var productId = Guid.NewGuid();
        var expectedResponse = new ProductResponse
        {
            Id = productId,
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true,
            ImageUrls = ["/api/v1/products/some-id/images/1"]
        };

        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true
        };

        _productServiceMock
            .Setup(s => s.UpdateProduct(productId, It.IsAny<UpdateProductRequest>(), It.IsAny<IReadOnlyList<Stream>?>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.UpdateProduct(productId, updateRequest, _validImages);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Patch_WhenProductNotFound_ShouldReturnNotFound()
    {
        var productId = Guid.NewGuid();

        _productServiceMock
            .Setup(s => s.UpdateProduct(productId, It.IsAny<UpdateProductRequest>(), It.IsAny<IReadOnlyList<Stream>?>()))
            .ThrowsAsync(new EntityNotFoundException("Product", productId.ToString()));

        var result = await _controller.UpdateProduct(productId, new UpdateProductRequest(), _validImages);

        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
        Assert.AreEqual(404, ((NotFoundObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenDuplicateCode_ShouldReturnConflict()
    {
        var productId = Guid.NewGuid();

        _productServiceMock
            .Setup(s => s.UpdateProduct(productId, It.IsAny<UpdateProductRequest>(), It.IsAny<IReadOnlyList<Stream>?>()))
            .ThrowsAsync(new EntityAlreadyExistsException("Product", "Code 'BURG001'"));

        var result = await _controller.UpdateProduct(productId, new UpdateProductRequest(), _validImages);

        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        Assert.AreEqual(409, ((ConflictObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenValidationFails_ShouldReturnBadRequest()
    {
        var productId = Guid.NewGuid();

        _productServiceMock
            .Setup(s => s.UpdateProduct(productId, It.IsAny<UpdateProductRequest>(), It.IsAny<IReadOnlyList<Stream>?>()))
            .ThrowsAsync(new ValidationException("code", "El código es inválido"));

        var result = await _controller.UpdateProduct(productId, new UpdateProductRequest(), _validImages);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        Assert.AreEqual(400, ((BadRequestObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        var productId = Guid.NewGuid();

        _productServiceMock
            .Setup(s => s.UpdateProduct(productId, It.IsAny<UpdateProductRequest>(), It.IsAny<IReadOnlyList<Stream>?>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.UpdateProduct(productId, new UpdateProductRequest(), _validImages);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result).StatusCode);
    }
}
