using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class ProductImagesControllerTests
{
    private Mock<IProductImageService> _productImageServiceMock = null!;
    private ProductImagesController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _productImageServiceMock = new Mock<IProductImageService>();
        _controller = new ProductImagesController(_productImageServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductImageExists_ShouldReturnFileContent()
    {
        var imageId = Guid.NewGuid();
        var imageBytes = new byte[] { 1, 2, 3 };

        _productImageServiceMock
            .Setup(s => s.GetProductImage(imageId))
            .ReturnsAsync(imageBytes);

        var result = await _controller.GetProductImage(imageId);

        Assert.IsInstanceOfType(result, typeof(FileContentResult));
        var fileResult = (FileContentResult)result;
        Assert.AreEqual("image/jpeg", fileResult.ContentType);
        Assert.AreEqual(imageBytes, fileResult.FileContents);
    }
}
