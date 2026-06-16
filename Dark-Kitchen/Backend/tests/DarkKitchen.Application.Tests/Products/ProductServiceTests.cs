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
using DarkKitchen.Shared;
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
    private IProductService _service = null!;
    private CreateProductRequest _validRequest = null!;
    private IReadOnlyList<Stream> _validImageStreams = null!;
    private Mock<IProductImporterExecutor> _executorMock = null!;
    private Mock<IAuditLogService> _auditLogServiceMock = null!;
    private User _currentUser = null!;

    [TestInitialize]
    public void Setup()
    {
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _productImageRepositoryMock = new Mock<IRepository<ProductImage>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IProductValidator>();
        _imageStorageMock = new Mock<IImageStorage>();
        _executorMock = new Mock<IProductImporterExecutor>();
        _auditLogServiceMock = new Mock<IAuditLogService>();
        _service = new ProductService(
            _productRepositoryMock.Object,
            _productImageRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object,
            _imageStorageMock.Object,
            _executorMock.Object,
            _auditLogServiceMock.Object);

        _currentUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@darkkitchen.com",
            Role = Roles.Admin
        };

        _productRepositoryMock
            .Setup(r => r.Add(It.IsAny<Product>()))
            .Returns((Product product) => product);

        _validRequest = new CreateProductRequest
        {
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Double burger with fries and a drink of your choice",
            ProductLine = "Combo burgers",
            Category = "Grill",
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
            .Setup(s => s.Save(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ReturnsAsync("storage/products/some-id/1.jpg");

        var expectedResponse = new ProductResponse
        {
            Id = Guid.NewGuid(),
            Code = "BURG001",
            Name = "Combo Burger XL",
            Description = "Double burger with fries and a drink of your choice",
            ProductLine = "Combo burgers",
            Category = "Grill",
            Price = 490.00m,
            IsActive = true,
            ImageUrls = ["/api/v1/product-images/some-image-id"]
        };

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(It.IsAny<Product>()))
            .Returns(expectedResponse);

        var result = await _service.CreateProduct(_validRequest, _validImageStreams, _currentUser);

        Assert.AreEqual(expectedResponse.Code, result.Code);
        Assert.AreEqual(expectedResponse.Name, result.Name);
        _productRepositoryMock.Verify(r => r.Add(It.Is<Product>(p =>
            p.Code == "BURG001"
            && p.Name == "Combo Burger XL"
            && p.Description == "Double burger with fries and a drink of your choice"
            && p.ProductLine == "Combo burgers"
            && p.Category == "Grill"
            && p.Price == 490.00m
            && p.IsActive == true)), Times.Once);
    }

    [TestMethod]
    public async Task CreateProduct_WhenInvalidRequest_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreateProductRequest>()))
            .Throws(new ValidationException("code", "Code can only contain letters and numbers"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateProduct(_validRequest, _validImageStreams, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateProduct_WhenCodeAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<System.Linq.Expressions.Expression<System.Func<Product, bool>>>()))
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
        var burger1 = new Product { Id = Guid.NewGuid(), Category = "Grill" };
        var burger2 = new Product { Id = Guid.NewGuid(), Category = "Grill" };
        var pizza = new Product { Id = Guid.NewGuid(), Category = "Oven" };
        var products = new List<Product> { burger1, burger2, pizza };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns((Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) => products.Where(pred.Compile()).ToList());

        _mapperMock.Setup(m => m.Map<ProductResponse>(burger1)).Returns(new ProductResponse { Id = burger1.Id, Category = "Grill" });
        _mapperMock.Setup(m => m.Map<ProductResponse>(burger2)).Returns(new ProductResponse { Id = burger2.Id, Category = "Grill" });

        var result = await _service.GetProducts(new GetProductsRequest { Category = ["Grill"] });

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
            Description = "Double burger with fries and a drink of your choice",
            ProductLine = "Combo burgers",
            Category = "Grill",
            Price = 490.00m,
            IsActive = true
        };

        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG002",
            Name = "Combo Burger XXL",
            Description = "Triple burger with fries and a drink of your choice",
            ProductLine = "Combo burgers",
            Category = "Grill",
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

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>()))
            .Returns([]);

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
    public async Task UpdateProduct_WhenMoreThanThreeImages_ShouldThrowValidationException()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Code = "BURG001" };
        IReadOnlyList<Stream> fourStreams = [new MemoryStream(), new MemoryStream(), new MemoryStream(), new MemoryStream()];

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.UpdateProduct(productId, new UpdateProductRequest { Code = "BURG001" }, fourStreams, _currentUser));

        _imageStorageMock.Verify(s => s.DeleteAll(It.IsAny<Guid>()), Times.Never);
        _productImageRepositoryMock.Verify(r => r.Add(It.IsAny<ProductImage>()), Times.Never);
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
            .Throws(new ValidationException("code", "Code can only contain letters and numbers"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.UpdateProduct(productId, new UpdateProductRequest(), null, _currentUser));

        _productRepositoryMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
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
            Category = "Grill",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "OLDCODE",
            Name = "New Name 12345",
            Description = "Old description that is long enough.",
            ProductLine = "Combo burgers",
            Category = "Grill",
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
            Category = "Grill",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG001",
            Name = "Same Name",
            Description = "Same desc",
            ProductLine = "Combo burgers",
            Category = "Grill",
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
            Category = "Grill",
            Price = 100m,
            IsActive = true,
        };
        var updateRequest = new UpdateProductRequest
        {
            Code = "BURG001",
            Name = "Same Name",
            Description = "Same desc",
            ProductLine = "Combo burgers",
            Category = "Grill",
            Price = 100m,
            IsActive = true,
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>()))
            .Returns([]);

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

    [TestMethod]
    public async Task GetProducts_WhenCalled_ShouldRequestImagesIncludeFromRepository()
    {
        Expression<Func<Product, object>>[] capturedIncludes = [];

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<Expression<Func<Product, object>>[]>()))
            .Callback<Expression<Func<Product, bool>>, Expression<Func<Product, object>>[]>((_, includes) => capturedIncludes = includes)
            .Returns([]);

        await _service.GetProducts(new GetProductsRequest());

        Assert.IsTrue(capturedIncludes.Length > 0, "GetAll should be called with at least one include to load images");
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImporterNameIsEmpty_ShouldThrowInvalidRequestException()
    {
        var request = new ImportProductsRequest()
        {
            ImporterName = string.Empty,
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<InvalidRequestException>(
            () => _service.ImportProductsAsync(request, _currentUser));
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenDataFileIsNull_ShouldThrowInvalidRequestException()
    {
        var request = new ImportProductsRequest()
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = null!,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<InvalidRequestException>(
            () => _service.ImportProductsAsync(request, _currentUser));
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenValidRequest_ShouldCallExecutor()
    {
        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await _service.ImportProductsAsync(request, _currentUser);

        _executorMock.Verify(e => e.ExecuteImportsAsync(request.ImporterName, request.DataFile), Times.Once);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenExecutorReturnsData_ShouldPersistProducts()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE001", "Product 1", "Description 1", "Line A", "Category A", 100m) { ImageFileNames = ["img1.jpg"] },
            new("CODE002", "Product 2", "Description 2", "Line B", "Category B", 200m) { ImageFileNames = ["img2.jpg"] }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream> { ["img1.jpg"] = Stream.Null, ["img2.jpg"] = Stream.Null }
        };

        await _service.ImportProductsAsync(request, _currentUser);

        _productRepositoryMock.Verify(r => r.Add(It.Is<Product>(p =>
            p.Code == "CODE001" && p.Name == "Product 1")), Times.Once);
        _productRepositoryMock.Verify(r => r.Add(It.Is<Product>(p =>
            p.Code == "CODE002" && p.Name == "Product 2")), Times.Once);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenExecutorReturnsData_ShouldReturnMappedProducts()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE001", "Product 1", "Description 1", "Line A", "Category A", 100m) { ImageFileNames = ["img1.jpg"] }
        };

        var expectedResponse = new ProductResponse
        {
            Id = Guid.NewGuid(),
            Code = "CODE001",
            Name = "Product 1",
            Description = "Description 1",
            ProductLine = "Line A",
            Category = "Category A",
            Price = 100m,
            IsActive = true
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(It.IsAny<Product>()))
            .Returns(expectedResponse);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream> { ["img1.jpg"] = Stream.Null }
        };

        var result = await _service.ImportProductsAsync(request, _currentUser);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual(expectedResponse.Code, result.First().Code);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImportedDataIsInvalid_ShouldThrowValidationException()
    {
        var importedData = new List<ImportedProductData>
        {
            new("AB", "Short", "Too short desc", "Line A", "Category A", 100m)
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _validatorMock
            .Setup(v => v.ValidateForImport(It.IsAny<ImportedProductData>(), It.IsAny<IReadOnlyDictionary<string, Stream>>()))
            .Throws(new ValidationException("code", "Code can only contain letters and numbers"));

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImportedProductCodeAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE001", "Product One Name", "Description long enough for validation", "Line A", "Category A", 100m)
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(true);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImportedProductHasNoImages_ShouldThrowValidationException()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE01", "Product One Name", "Description long enough for validation", "Line A", "Category A", 100m)
            {
                ImageFileNames = []
            }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _validatorMock
            .Setup(v => v.ValidateForImport(It.Is<ImportedProductData>(d => !d.ImageFileNames.Any()), It.IsAny<IReadOnlyDictionary<string, Stream>>()))
            .Throws(new ValidationException("images", "At least one image is required"));

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImportedProductHasMoreThanThreeImages_ShouldThrowValidationException()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE01", "Product One Name", "Description long enough for validation", "Line A", "Category A", 100m)
            {
                ImageFileNames = ["img1.jpg", "img2.jpg", "img3.jpg", "img4.jpg"]
            }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _validatorMock
            .Setup(v => v.ValidateForImport(It.Is<ImportedProductData>(d => d.ImageFileNames.Count() > 3), It.IsAny<IReadOnlyDictionary<string, Stream>>()))
            .Throws(new ValidationException("images", "A product cannot have more than 3 images"));

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImageFilenameNotFoundInDictionary_ShouldThrowValidationException()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE01", "Product One Name", "Description long enough for validation", "Line A", "Category A", 100m)
            {
                ImageFileNames = ["img1.jpg"]
            }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _validatorMock
            .Setup(v => v.ValidateForImport(
                It.IsAny<ImportedProductData>(),
                It.Is<IReadOnlyDictionary<string, Stream>>(d => !d.ContainsKey("img1.jpg"))))
            .Throws(new ValidationException("images", "Image file 'img1.jpg' was not found in the uploaded files"));

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _productRepositoryMock.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenImagesAreValid_ShouldPersistImagesToStorage()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE01", "Product One Name", "Description long enough for validation", "Line A", "Category A", 100m)
            {
                ImageFileNames = ["img1.jpg", "img2.jpg"]
            }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>
            {
                ["img1.jpg"] = Stream.Null,
                ["img2.jpg"] = Stream.Null
            }
        };

        await _service.ImportProductsAsync(request, _currentUser);

        _imageStorageMock.Verify(s => s.Save(It.IsAny<Guid>(), 1, It.IsAny<Stream>()), Times.Once);
        _imageStorageMock.Verify(s => s.Save(It.IsAny<Guid>(), 2, It.IsAny<Stream>()), Times.Once);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenProductsPersisted_ShouldLogAuditForEachProduct()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE001", "Product 1", "Description 1", "Line A", "Category A", 100m) { ImageFileNames = ["img1.jpg"] },
            new("CODE002", "Product 2", "Description 2", "Line B", "Category B", 200m) { ImageFileNames = ["img2.jpg"] }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream> { ["img1.jpg"] = Stream.Null, ["img2.jpg"] = Stream.Null }
        };

        await _service.ImportProductsAsync(request, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            It.IsAny<Guid>(),
            AuditAction.Create,
            "Product created. Code: 'CODE001', Name: 'Product 1'.",
            _currentUser), Times.Once);
        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            It.IsAny<Guid>(),
            AuditAction.Create,
            "Product created. Code: 'CODE002', Name: 'Product 2'.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenProductPersisted_ShouldLogAuditWithKeyFields()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE001", "Product One Name", "Description long enough", "Line A", "Category A", 100m) { ImageFileNames = ["img1.jpg"] }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream> { ["img1.jpg"] = Stream.Null }
        };

        await _service.ImportProductsAsync(request, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Product,
            It.IsAny<Guid>(),
            AuditAction.Create,
            "Product created. Code: 'CODE001', Name: 'Product One Name'.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenValidationFails_ShouldNotLogAudit()
    {
        var importedData = new List<ImportedProductData>
        {
            new("AB", "Short", "Too short desc", "Line A", "Category A", 100m)
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _validatorMock
            .Setup(v => v.ValidateForImport(It.IsAny<ImportedProductData>(), It.IsAny<IReadOnlyDictionary<string, Stream>>()))
            .Throws(new ValidationException("code", "Code can only contain letters and numbers"));

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task ImportProductsAsync_WhenCodeAlreadyExists_ShouldNotLogAudit()
    {
        var importedData = new List<ImportedProductData>
        {
            new("CODE001", "Product One Name", "Description long enough for validation", "Line A", "Category A", 100m) { ImageFileNames = ["img1.jpg"] }
        };

        _executorMock
            .Setup(e => e.ExecuteImportsAsync(It.IsAny<string>(), It.IsAny<Stream>()))
            .ReturnsAsync(importedData);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(true);

        var request = new ImportProductsRequest
        {
            ImporterName = "DarkKitchen.SampleImporter.dll",
            DataFile = Stream.Null,
            Images = new Dictionary<string, Stream>()
        };

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.ImportProductsAsync(request, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenImagesProvided_ShouldDeleteExistingImageRecords()
    {
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Code = "BURG001" };
        var existingImages = new List<ProductImage>
        {
            new() { Id = Guid.NewGuid(), ProductId = productId, Index = 1 },
            new() { Id = Guid.NewGuid(), ProductId = productId, Index = 2 },
        };

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(existingProduct);

        _productRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(false);

        _productImageRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<ProductImage, bool>>>()))
            .Returns(existingImages);

        _imageStorageMock
            .Setup(s => s.Save(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<Stream>()))
            .ReturnsAsync("products/img.jpg");

        _mapperMock
            .Setup(m => m.Map<ProductResponse>(existingProduct))
            .Returns(new ProductResponse { Id = productId });

        await _service.UpdateProduct(productId, new UpdateProductRequest { Code = "BURG001" }, [new MemoryStream()], _currentUser);

        _productImageRepositoryMock.Verify(r => r.Delete(It.IsAny<ProductImage>()), Times.Exactly(existingImages.Count));
    }
}
