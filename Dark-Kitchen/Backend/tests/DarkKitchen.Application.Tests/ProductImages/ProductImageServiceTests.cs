using System.Linq.Expressions;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.ProductImages;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.ProductImages;

[TestClass]
public class ProductImageServiceTests
{
    private Mock<IRepository<ProductImage>> _productImageRepositoryMock = null!;
    private Mock<IImageStorage> _imageStorageMock = null!;
    private IProductImageService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _productImageRepositoryMock = new Mock<IRepository<ProductImage>>();
        _imageStorageMock = new Mock<IImageStorage>();
        _service = new ProductImageService(
            _productImageRepositoryMock.Object,
            _imageStorageMock.Object);
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductImageExists_ShouldReturnImageBytes()
    {
        var imageId = Guid.NewGuid();
        var filePath = $"products/some-product/{imageId}.jpg";
        var expectedBytes = new byte[] { 1, 2, 3 };

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>(), It.IsAny<Expression<Func<ProductImage, object>>[]>()))
            .Returns([new ProductImage { Id = imageId, FilePath = filePath }]);

        _imageStorageMock
            .Setup(s => s.Get(filePath))
            .ReturnsAsync(expectedBytes);

        var result = await _service.GetProductImage(imageId);

        Assert.AreEqual(expectedBytes, result);
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductImageNotFound_ShouldThrowEntityNotFoundException()
    {
        var imageId = Guid.NewGuid();

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>(), It.IsAny<Expression<Func<ProductImage, object>>[]>()))
            .Returns([]);

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.GetProductImage(imageId));
    }
}
