using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Products;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Products;

[TestClass]
public class ProductServiceTests
{
    private Mock<IRepository<Product>> _productRepositoryMock = null!;
    private Mock<IRepository<ProductImage>> _productImageRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IProductValidator> _validatorMock = null!;
    private Mock<IImageStorage> _imageStorageMock = null!;
    private Mock<IAuditLogService> _auditLogServiceMock = null!;
    private IProductService _service = null!;
    private CreateProductRequest _validRequest = null!;
    private IReadOnlyList<Stream> _validImageStreams = null!;
    private User _currentUser = null!;

    [TestInitialize]
    public void Setup()
    {
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _productImageRepositoryMock = new Mock<IRepository<ProductImage>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IProductValidator>();
        _imageStorageMock = new Mock<IImageStorage>();
        _auditLogServiceMock = new Mock<IAuditLogService>();
        _service = new ProductService(
            _productRepositoryMock.Object,
            _productImageRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object,
            _imageStorageMock.Object,
            _auditLogServiceMock.Object);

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

        _currentUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@darkkitchen.com",
        };
    }

    [TestMethod]
    public async Task CreateProduct_WhenValidRequest_ShouldReturnProductResponse()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _imageStorageMock
            .Setup(s => s.Save(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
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

        var result = await _service.CreateProduct(_validRequest, _validImageStreams, _currentUser);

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
            () => _service.CreateProduct(_validRequest, _validImageStreams, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenCodeAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.CreateProduct(_validRequest, _validImageStreams, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenImageStreamsIsEmpty_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProduct(_validRequest, [], _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenImageStreamContainsNull_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProduct(_validRequest, [null!], _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenMoreThanThreeImages_ShouldThrowValidationException()
    {
        IReadOnlyList<Stream> fourStreams = [new MemoryStream(), new MemoryStream(), new MemoryStream(), new MemoryStream()];

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProduct(_validRequest, fourStreams, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductImageExists_ShouldReturnImageBytes()
    {
        var productId = Guid.NewGuid();
        var filePath = $"products/{productId}/1.jpg";
        var expectedBytes = new byte[] { 1, 2, 3 };

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>(), It.IsAny<Expression<Func<ProductImage, object>>[]>()))
            .Returns([new ProductImage { ProductId = productId, Index = 1, FilePath = filePath }]);

        _imageStorageMock
            .Setup(s => s.Get(filePath))
            .ReturnsAsync(expectedBytes);

        var result = await _service.GetProductImage(productId, 1);

        Assert.AreEqual(expectedBytes, result);
    }

    [TestMethod]
    public async Task GetProductImage_WhenProductImageNotFound_ShouldThrowEntityNotFoundException()
    {
        var productId = Guid.NewGuid();

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>(), It.IsAny<Expression<Func<ProductImage, object>>[]>()))
            .Returns([]);

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.GetProductImage(productId, 1));
    }

    [TestMethod]
    public async Task GetProducts_WhenCalled_ShouldReturnMappedProducts()
    {
        var product = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL" };
        var expectedResponse = new ProductResponse { Id = product.Id, Code = "BURG001", Name = "Combo Burger XL" };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns([product]);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(product))
            .Returns(expectedResponse);

        var result = await _service.GetProducts(new GetProductsRequest());

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(expectedResponse, result[0]);
    }

    [TestMethod]
    public async Task GetProducts_WhenProductLineProvided_ShouldReturnOnlyMatchingProducts()
    {
        var burger = new Product { Id = Guid.NewGuid(), ProductLine = "Burgers" };
        var pizza = new Product { Id = Guid.NewGuid(), ProductLine = "Pizzas" };
        var products = new List<Product> { burger, pizza };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns((Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) => products.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(burger))
            .Returns(new ProductResponse { Id = burger.Id, ProductLine = "Burgers" });

        var result = await _service.GetProducts(new GetProductsRequest { ProductLine = "Burgers" });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Burgers", result[0].ProductLine);
    }

    [TestMethod]
    public async Task GetProducts_WhenNameProvided_ShouldReturnOnlyMatchingProducts()
    {
        var burger = new Product { Id = Guid.NewGuid(), Name = "Combo Burger XL" };
        var pizza = new Product { Id = Guid.NewGuid(), Name = "Pizza Napolitana" };
        var products = new List<Product> { burger, pizza };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns((Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) => products.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(burger))
            .Returns(new ProductResponse { Id = burger.Id, Name = "Combo Burger XL" });

        var result = await _service.GetProducts(new GetProductsRequest { Name = "Burger" });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Combo Burger XL", result[0].Name);
    }

    [TestMethod]
    public async Task GetProducts_WhenCategoryProvided_ShouldReturnOnlyMatchingProducts()
    {
        var burger1 = new Product { Id = Guid.NewGuid(), Category = "Parrilla" };
        var burger2 = new Product { Id = Guid.NewGuid(), Category = "Parrilla" };
        var pizza = new Product { Id = Guid.NewGuid(), Category = "Horno" };
        var products = new List<Product> { burger1, burger2, pizza };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns((Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) => products.Where(pred.Compile()).ToList());

        _mapperMock.Setup(m => m.Map<ProductResponse>(burger1)).Returns(new ProductResponse { Id = burger1.Id, Category = "Parrilla" });
        _mapperMock.Setup(m => m.Map<ProductResponse>(burger2)).Returns(new ProductResponse { Id = burger2.Id, Category = "Parrilla" });

        var result = await _service.GetProducts(new GetProductsRequest { Category = ["Parrilla"] });

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public async Task GetProducts_WhenIsActiveProvided_ShouldReturnOnlyMatchingProducts()
    {
        var active1 = new Product { Id = Guid.NewGuid(), IsActive = true };
        var active2 = new Product { Id = Guid.NewGuid(), IsActive = true };
        var inactive = new Product { Id = Guid.NewGuid(), IsActive = false };
        var products = new List<Product> { active1, active2, inactive };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns((Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) => products.Where(pred.Compile()).ToList());

        _mapperMock.Setup(m => m.Map<ProductResponse>(active1)).Returns(new ProductResponse { Id = active1.Id, IsActive = true });
        _mapperMock.Setup(m => m.Map<ProductResponse>(active2)).Returns(new ProductResponse { Id = active2.Id, IsActive = true });

        var result = await _service.GetProducts(new GetProductsRequest { IsActive = true });

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public async Task GetProducts_WhenCodeProvided_ShouldReturnOnlyMatchingProducts()
    {
        var burger = new Product { Id = Guid.NewGuid(), Code = "BURG001" };
        var pizza = new Product { Id = Guid.NewGuid(), Code = "PIZZ001" };
        var products = new List<Product> { burger, pizza };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns((Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) => products.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(burger))
            .Returns(new ProductResponse { Id = burger.Id, Code = "BURG001" });

        var result = await _service.GetProducts(new GetProductsRequest { Code = "BURG001" });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("BURG001", result[0].Code);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenProductExists_ShouldUpdateAndReturnResponse()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product
        {
            Id = productId,
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true
        };

        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG002",
            Name = "Combo Burger XXL",
            Description = "Hamburguesa triple con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 590.00m,
            IsActive = true
        };

        var expectedResponse = new ProductResponse
        {
            Id = productId,
            Code = "BURG002",
            Name = "Combo Burger XXL"
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(expectedResponse);

        var result = await _service.UpdateProduct(productId, updateRequest, null, _currentUser);

        Assert.AreEqual(expectedResponse, result);
        _productRepositoryMock.Verify(r => r.Update(existingProduct), Times.Once);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenProductNotFound_ShouldThrowEntityNotFoundException()
    {
        var productId = Guid.NewGuid();

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Throws(new EntityNotFoundException("Product", productId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.UpdateProduct(productId, new UpdateProductRequest(), null, _currentUser));

        _productRepositoryMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenCodeAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Code = "BURG001" };
        var updateRequest = new UpdateProductRequest { Code = "BURG002" };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.UpdateProduct(productId, updateRequest, null, _currentUser));

        _productRepositoryMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenImagesProvided_ShouldReplaceImages()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Code = "BURG001" };
        var newStream = new MemoryStream();
        IReadOnlyList<Stream> newStreams = [newStream];

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _imageStorageMock
            .Setup(s => s.Save(productId, 1, newStream))
            .ReturnsAsync($"products/{productId}/1.jpg");

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, new UpdateProductRequest { Code = "BURG001" }, newStreams, _currentUser);

        _imageStorageMock.Verify(s => s.DeleteAll(productId), Times.Once);
        _productImageRepositoryMock.Verify(r => r.Add(It.Is<ProductImage>(i => i.ProductId == productId && i.Index == 1)), Times.Once);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenNoImagesProvided_ShouldNotReplaceImages()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Code = "BURG001" };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, new UpdateProductRequest { Code = "BURG001" }, null, _currentUser);

        _imageStorageMock.Verify(s => s.DeleteAll(It.IsAny<Guid>()), Times.Never);
        _productImageRepositoryMock.Verify(r => r.Add(It.IsAny<ProductImage>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenInvalidRequest_ShouldThrowValidationException()
    {
        var productId = Guid.NewGuid();

        _validatorMock
            .Setup(v => v.ValidateForUpdate(It.IsAny<UpdateProductRequest>()))
            .Throws(new ValidationException("code", "El código es inválido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.UpdateProduct(productId, new UpdateProductRequest(), null, _currentUser));

        _productRepositoryMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task GetProducts_WhenCalled_ShouldRequestImagesIncludeFromRepository()
    {
        Expression<Func<Product, object>>[] capturedIncludes = [];

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Callback<Expression<Func<Product, bool>>, Expression<Func<Product, object>>[]>((_, includes) => capturedIncludes = includes)
            .Returns([]);

        await _service.GetProducts(new GetProductsRequest());

        Assert.IsTrue(capturedIncludes.Length > 0, "GetAll debe llamarse con al menos un include para cargar las imágenes");
    }

    [TestMethod]
    public async Task CreateProduct_WhenSuccessful_ShouldLogAuditWithKeyFields()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _imageStorageMock
            .Setup(s => s.Save(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ReturnsAsync("storage/products/some-id/1.jpg");

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(It.IsAny<Product>()))
            .Returns(new ProductResponse());

        await _service.CreateProduct(_validRequest, _validImageStreams, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            It.IsAny<Guid>(),
            AuditAction.Create,
            "Product created. Code: 'BURG001', Name: 'Combo Burger XL'.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task CreateProduct_WhenValidationFails_ShouldNotLogAudit()
    {
        _validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreateProductRequest>()))
            .Throws(new ValidationException("code", "code is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProduct(_validRequest, _validImageStreams, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenCodeAlreadyExists_ShouldNotLogAudit()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.CreateProduct(_validRequest, _validImageStreams, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenFieldChanges_ShouldLogAuditWithDiffDescription()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product
        {
            Id = productId,
            Code = "OLDCODE",
            Name = "Old Name 12345",
            Description = "Old description that is long enough.",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "OLDCODE",
            Name = "New Name 12345",
            Description = "Old description that is long enough.",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 150m,
            IsActive = false,
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, updateRequest, null, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            productId,
            AuditAction.Update,
            "Product updated. Name: 'Old Name 12345' -> 'New Name 12345'; Price: 100 -> 150; IsActive: True -> False.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenAllFieldsChange_ShouldLogEachFieldChange()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product
        {
            Id = productId,
            Code = "OLD",
            Name = "Old",
            Description = "Old desc",
            ProductLine = "Old line",
            Category = "Old cat",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "NEW",
            Name = "New",
            Description = "New desc",
            ProductLine = "New line",
            Category = "New cat",
            Price = 200m,
            IsActive = false,
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, updateRequest, null, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            productId,
            AuditAction.Update,
            "Product updated. Code: 'OLD' -> 'NEW'; Name: 'Old' -> 'New'; Description: 'Old desc' -> 'New desc'; ProductLine: 'Old line' -> 'New line'; Category: 'Old cat' -> 'New cat'; Price: 100 -> 200; IsActive: True -> False.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenNoFieldChangesAndNoImages_ShouldLogNoChangesDescription()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product
        {
            Id = productId,
            Code = "BURG001",
            Name = "Same Name",
            Description = "Same desc",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG001",
            Name = "Same Name",
            Description = "Same desc",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 100m,
            IsActive = true,
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, updateRequest, null, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            productId,
            AuditAction.Update,
            "Product updated. No field changes detected.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenOnlyImagesReplaced_ShouldLogImagesReplaced()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product
        {
            Id = productId,
            Code = "BURG001",
            Name = "Same Name",
            Description = "Same desc",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG001",
            Name = "Same Name",
            Description = "Same desc",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 100m,
            IsActive = true,
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _imageStorageMock
            .Setup(s => s.Save(productId, 1, It.IsAny<Stream>()))
            .ReturnsAsync($"products/{productId}/1.jpg");

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, updateRequest, [new MemoryStream()], _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            productId,
            AuditAction.Update,
            "Product updated. Images: replaced.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenValidationFails_ShouldNotLogAudit()
    {
        var productId = Guid.NewGuid();

        _validatorMock
            .Setup(v => v.ValidateForUpdate(It.IsAny<UpdateProductRequest>()))
            .Throws(new ValidationException("code", "code is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.UpdateProduct(productId, new UpdateProductRequest(), null, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenProductNotFound_ShouldNotLogAudit()
    {
        var productId = Guid.NewGuid();

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Throws(new EntityNotFoundException("Product", productId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.UpdateProduct(productId, new UpdateProductRequest(), null, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenCodeAlreadyExists_ShouldNotLogAudit()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Code = "BURG001" };
        var updateRequest = new UpdateProductRequest { Code = "BURG002" };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.UpdateProduct(productId, updateRequest, null, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }
}
