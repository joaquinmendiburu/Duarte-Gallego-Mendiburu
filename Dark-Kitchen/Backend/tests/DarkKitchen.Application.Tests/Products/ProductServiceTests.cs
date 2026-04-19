using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Products;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Products;

[TestClass]
public class ProductServiceTests
{
    private Mock<IRepository<Product>> _productRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IProductValidator> _validatorMock = null!;
    private Mock<IImageStorage> _imageStorageMock = null!;
    private IProductService _service = null!;
    private CreateProductRequest _validRequest = null!;
    private IReadOnlyList<Stream> _validImageStreams = null!;

    [TestInitialize]
    public void Setup()
    {
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IProductValidator>();
        _imageStorageMock = new Mock<IImageStorage>();
        _service = new ProductService(
            _productRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object,
            _imageStorageMock.Object);

        _productRepositoryMock
            .Setup(r => r.Add(It.IsAny<Product>()))
            .Returns((Product product) => product);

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

        _validImageStreams = [new MemoryStream()];
    }

    [TestMethod]
    public async Task CreateProduct_WhenValidRequest_ShouldReturnProductResponse()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<System.Linq.Expressions.Expression<System.Func<Product, bool>>>()))
            .Returns(false);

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

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(It.IsAny<Product>()))
            .Returns(expectedResponse);

        var result = await _service.CreateProductAsync(_validRequest, _validImageStreams);

        Assert.AreEqual(expectedResponse.Code, result.Code);
        Assert.AreEqual(expectedResponse.Name, result.Name);
        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
    }

    [TestMethod]
    public async Task CreateProduct_WhenInvalidRequest_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreateProductRequest>()))
            .Throws(new ValidationException("code", "El código es inválido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProductAsync(_validRequest, _validImageStreams));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenCodeAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<System.Linq.Expressions.Expression<System.Func<Product, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.CreateProductAsync(_validRequest, _validImageStreams));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenImageStreamsIsEmpty_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProductAsync(_validRequest, []));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenImageStreamContainsNull_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProductAsync(_validRequest, [null!]));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenMoreThanThreeImages_ShouldThrowValidationException()
    {
        IReadOnlyList<Stream> fourStreams = [new MemoryStream(), new MemoryStream(), new MemoryStream(), new MemoryStream()];

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProductAsync(_validRequest, fourStreams));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }
}
