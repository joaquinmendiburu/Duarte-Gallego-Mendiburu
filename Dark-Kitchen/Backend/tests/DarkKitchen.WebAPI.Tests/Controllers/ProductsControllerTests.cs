using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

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
        _controller = new ProductsController(_productServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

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
}
