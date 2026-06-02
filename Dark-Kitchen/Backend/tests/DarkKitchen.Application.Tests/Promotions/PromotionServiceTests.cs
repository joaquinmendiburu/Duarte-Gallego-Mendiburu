using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Promotions;

[TestClass]
public class PromotionServiceTests
{
    private Mock<IRepository<Promotion>> _promotionRepositoryMock = null!;
    private Mock<IRepository<Product>> _productRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IPromotionValidator> _validatorMock = null!;
    private Mock<IAuditLogService> _auditLogServiceMock = null!;
    private IPromotionService _service = null!;
    private CreatePromotionRequest _validRequest = null!;
    private User _currentUser = null!;

    [TestInitialize]
    public void Setup()
    {
        _promotionRepositoryMock = new Mock<IRepository<Promotion>>();
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IPromotionValidator>();
        _auditLogServiceMock = new Mock<IAuditLogService>();
        _service = new PromotionService(
            _promotionRepositoryMock.Object,
            _productRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object,
            _auditLogServiceMock.Object);

        _promotionRepositoryMock
            .Setup(r => r.Add(It.IsAny<Promotion>()))
            .Returns((Promotion p) => p);

        _validRequest = new CreatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };

        _currentUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@darkkitchen.com",
        };
    }

    [TestMethod]
    public async Task CreatePromotion_WhenValidRequest_ShouldReturnPromotionResponse()
    {
        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(It.IsAny<Promotion>()))
            .Returns(
                (Promotion p) =>
                    new PromotionResponse
                    {
                        Id = p.Id,
                        Name = p.Name,
                        ValidFrom = p.ValidFrom,
                        ValidTo = p.ValidTo,
                        DiscountPercentage = p.DiscountPercentage,
                    });

        var response = await _service.CreatePromotion(_validRequest, _currentUser);

        Assert.AreEqual(_validRequest.Name, response.Name);
        Assert.AreEqual(_validRequest.DiscountPercentage, response.DiscountPercentage);
        _promotionRepositoryMock.Verify(r => r.Add(It.IsAny<Promotion>()), Times.Once);
    }

    [TestMethod]
    public async Task CreatePromotion_WhenInvalidRequest_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreatePromotionRequest>()))
            .Throws(new ValidationException("name", "El campo name es requerido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.CreatePromotion(_validRequest, _currentUser));

        _promotionRepositoryMock.Verify(r => r.Add(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenValidRequest_ShouldReturnPromotionResponse()
    {
        var id = Guid.NewGuid();
        var existingPromotion = new Promotion
        {
            Id = id,
            Name = "Black Friday",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 8, 31),
            DiscountPercentage = 15m,
        };
        var request = new UpdatePromotionRequest
        {
            Name = "Black Friday Updated",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-09-30",
            DiscountPercentage = 20m,
        };
        var expectedResponse = new PromotionResponse
        {
            Id = id,
            Name = "Black Friday Updated",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 9, 30),
            DiscountPercentage = 20m,
        };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(existingPromotion);

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(existingPromotion))
            .Returns(expectedResponse);

        var response = await _service.UpdatePromotion(id, request, _currentUser);

        Assert.AreEqual(expectedResponse, response);
        _promotionRepositoryMock.Verify(r => r.Update(existingPromotion), Times.Once);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenInvalidRequest_ShouldThrowValidationException()
    {
        var id = Guid.NewGuid();

        _validatorMock
            .Setup(v => v.ValidateForUpdate(It.IsAny<UpdatePromotionRequest>()))
            .Throws(new ValidationException("name", "El campo name es requerido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.UpdatePromotion(id, new UpdatePromotionRequest(), _currentUser));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenPromotionNotFound_ShouldThrowEntityNotFoundException()
    {
        var id = Guid.NewGuid();

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Throws(new EntityNotFoundException("Promotion", id.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.UpdatePromotion(id, new UpdatePromotionRequest(), _currentUser));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task GetPromotions_WhenAdminAndIncludeAll_ShouldReturnAllPromotions()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var active = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
        };
        var expired = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Expired",
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(-1),
            DiscountPercentage = 20m,
        };
        var promotions = new List<Promotion> { active, expired };
        var request = new GetPromotionsRequest { IncludeAll = true };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(active))
            .Returns(new PromotionResponse { Id = active.Id, Name = active.Name });
        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(expired))
            .Returns(new PromotionResponse { Id = expired.Id, Name = expired.Name });

        var response = await _service.GetPromotions(request, true);

        Assert.AreEqual(2, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenAdminWithoutIncludeAll_ShouldReturnOnlyActivePromotions()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var active = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
        };
        var expired = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Expired",
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(-1),
            DiscountPercentage = 20m,
        };
        var promotions = new List<Promotion> { active, expired };
        var request = new GetPromotionsRequest { IncludeAll = false };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(active))
            .Returns(new PromotionResponse { Id = active.Id, Name = active.Name });

        var response = await _service.GetPromotions(request, true);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(active.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenClientAndIncludeAllTrue_ShouldIgnoreIncludeAll()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var active = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
        };
        var expired = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Expired",
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(-1),
            DiscountPercentage = 20m,
        };
        var promotions = new List<Promotion> { active, expired };
        var request = new GetPromotionsRequest { IncludeAll = true };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(active))
            .Returns(new PromotionResponse { Id = active.Id, Name = active.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(active.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenDateProvided_ShouldFilterByProvidedDate()
    {
        var junePromotion = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Promo Junio",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 6, 30),
            DiscountPercentage = 15m,
        };
        var aprilPromotion = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Promo Abril",
            ValidFrom = new DateOnly(2026, 4, 1),
            ValidTo = new DateOnly(2026, 4, 30),
            DiscountPercentage = 10m,
        };
        var promotions = new List<Promotion> { junePromotion, aprilPromotion };
        var request = new GetPromotionsRequest { Date = "2026-06-15" };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(junePromotion))
            .Returns(new PromotionResponse { Id = junePromotion.Id, Name = junePromotion.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(junePromotion.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenNoDateProvided_ShouldUseCurrentDate()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var activeToday = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active Today",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
        };
        var expiredYesterday = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Expired",
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(-1),
            DiscountPercentage = 20m,
        };
        var promotions = new List<Promotion> { activeToday, expiredYesterday };
        var request = new GetPromotionsRequest();

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(activeToday))
            .Returns(new PromotionResponse { Id = activeToday.Id, Name = activeToday.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(activeToday.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenInvalidDateFormat_ShouldThrowValidationException()
    {
        var request = new GetPromotionsRequest { Date = "not-a-date" };

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetPromotions(request, false));
    }

    [TestMethod]
    public async Task AssociateProduct_WhenValidRequest_ShouldReturnPromotionWithProducts()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var promotion = new Promotion { Id = promotionId, Name = "Black Friday", DiscountPercentage = 15m };
        var product = new Product { Id = productId, Code = "BURG001", Name = "Combo Burger XL" };
        var request = new AssociateProductRequest { ProductId = productId };
        var expectedResponse = new PromotionWithProductsResponse
        {
            Id = promotionId,
            Name = "Black Friday",
            Products = [new ProductSummaryResponse { Id = productId, Code = "BURG001", Name = "Combo Burger XL" }],
        };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(product);

        _mapperMock
            .Setup(m => m.Map<PromotionWithProductsResponse>(promotion))
            .Returns(expectedResponse);

        var response = await _service.AssociateProduct(promotionId, request);

        Assert.AreEqual(expectedResponse, response);
        _promotionRepositoryMock.Verify(r => r.Update(promotion), Times.Once);
    }

    [TestMethod]
    public async Task AssociateProduct_WhenPromotionNotFound_ShouldThrowEntityNotFoundException()
    {
        var promotionId = Guid.NewGuid();
        var request = new AssociateProductRequest { ProductId = Guid.NewGuid() };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Throws(new EntityNotFoundException("Promotion", promotionId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.AssociateProduct(promotionId, request));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task AssociateProduct_WhenProductNotFound_ShouldThrowEntityNotFoundException()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var request = new AssociateProductRequest { ProductId = productId };
        var promotion = new Promotion { Id = promotionId };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Throws(new EntityNotFoundException("Product", productId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.AssociateProduct(promotionId, request));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task AssociateProduct_WhenProductAlreadyAssociated_ShouldThrowEntityAlreadyAssociatedException()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Code = "BURG001" };
        var promotion = new Promotion { Id = promotionId, Products = [product] };
        var request = new AssociateProductRequest { ProductId = productId };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(product);

        await Assert.ThrowsExceptionAsync<EntityAlreadyAssociatedException>(() =>
            _service.AssociateProduct(promotionId, request));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task DisassociateProduct_WhenValidRequest_ShouldRemoveProductFromPromotion()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Code = "BURG001" };
        var promotion = new Promotion { Id = promotionId, Products = [product] };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        await _service.DisassociateProduct(promotionId, productId);

        Assert.AreEqual(0, promotion.Products.Count);
        _promotionRepositoryMock.Verify(r => r.Update(promotion), Times.Once);
    }

    [TestMethod]
    public async Task DisassociateProduct_WhenPromotionNotFound_ShouldThrowRelationNotFoundException()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Throws(new EntityNotFoundException("Promotion", promotionId.ToString()));

        await Assert.ThrowsExceptionAsync<RelationNotFoundException>(() =>
            _service.DisassociateProduct(promotionId, productId));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task GetPromotions_WhenCalled_ShouldIncludeProductsInResponse()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var product = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL" };
        var promotion = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [product],
        };
        var request = new GetPromotionsRequest();

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns([promotion]);

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(promotion))
            .Returns(new PromotionResponse
            {
                Id = promotion.Id,
                Name = promotion.Name,
                Products = [new ProductSummaryResponse { Id = product.Id, Code = product.Code, Name = product.Name }],
            });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(1, response[0].Products.Count);
        Assert.AreEqual(product.Id, response[0].Products[0].Id);
    }

    [TestMethod]
    public async Task DisassociateProduct_WhenProductNotAssociated_ShouldThrowRelationNotFoundException()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var promotion = new Promotion { Id = promotionId, Products = [] };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        await Assert.ThrowsExceptionAsync<RelationNotFoundException>(() =>
            _service.DisassociateProduct(promotionId, productId));

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductLineProvided_ShouldReturnPromotionsContainingAtLeastOneMatchingProduct()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var pastaProduct = new Product { Id = Guid.NewGuid(), Code = "PAST003", Name = "Pasta Bologne", ProductLine = "Pastas" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var pastaPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Pasta Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 15m,
            Products = [pastaProduct],
        };
        var promotions = new List<Promotion> { burgerPromo, pastaPromo };
        var request = new GetPromotionsRequest { ProductLine = "Combo burgers" };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(burgerPromo))
            .Returns(new PromotionResponse { Id = burgerPromo.Id, Name = burgerPromo.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(burgerPromo.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductLineDoesNotMatchAny_ShouldReturnEmptyList()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var promotions = new List<Promotion> { burgerPromo };
        var request = new GetPromotionsRequest { ProductLine = "Pizzas" };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(0, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductCodeProvided_ShouldReturnPromotionsContainingThatProduct()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var pastaProduct = new Product { Id = Guid.NewGuid(), Code = "PAST003", Name = "Pasta Bologne", ProductLine = "Pastas" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var pastaPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Pasta Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 15m,
            Products = [pastaProduct],
        };
        var promotions = new List<Promotion> { burgerPromo, pastaPromo };
        var request = new GetPromotionsRequest { ProductCode = "BURG001" };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(burgerPromo))
            .Returns(new PromotionResponse { Id = burgerPromo.Id, Name = burgerPromo.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(burgerPromo.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductCodeDoesNotMatchAny_ShouldReturnEmptyList()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var promotions = new List<Promotion> { burgerPromo };
        var request = new GetPromotionsRequest { ProductCode = "NOPE999" };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(0, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductLineAndProductCodeMatchSameProduct_ShouldReturnPromotion()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var promotions = new List<Promotion> { burgerPromo };
        var request = new GetPromotionsRequest
        {
            ProductLine = "Combo burgers",
            ProductCode = "BURG001",
        };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(burgerPromo))
            .Returns(new PromotionResponse { Id = burgerPromo.Id, Name = burgerPromo.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(burgerPromo.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductLineAndProductCodeMatchDifferentProductsInSamePromotion_ShouldReturnEmptyList()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var productA = new Product
        {
            Id = Guid.NewGuid(),
            Code = "PAST003",
            Name = "Mislabeled Combo",
            ProductLine = "Combo burgers",
        };
        var productB = new Product
        {
            Id = Guid.NewGuid(),
            Code = "BURG001",
            Name = "Mislabeled Pasta",
            ProductLine = "Pastas",
        };
        var mixedPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Mixed Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [productA, productB],
        };
        var promotions = new List<Promotion> { mixedPromo };
        var request = new GetPromotionsRequest
        {
            ProductLine = "Combo burgers",
            ProductCode = "BURG001",
        };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(0, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenDateAndProductLineProvided_ShouldAndBothFilters()
    {
        var burgerJune = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var pastaJune = new Product { Id = Guid.NewGuid(), Code = "PAST003", Name = "Pasta Bologne", ProductLine = "Pastas" };
        var burgerApril = new Product { Id = Guid.NewGuid(), Code = "BURG002", Name = "Combo Burger Mini", ProductLine = "Combo burgers" };
        var activeMatching = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active + Combo burgers",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 6, 30),
            DiscountPercentage = 10m,
            Products = [burgerJune],
        };
        var activeWrongLine = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active + Pastas",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 6, 30),
            DiscountPercentage = 15m,
            Products = [pastaJune],
        };
        var expiredMatching = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Expired + Combo burgers",
            ValidFrom = new DateOnly(2026, 4, 1),
            ValidTo = new DateOnly(2026, 4, 30),
            DiscountPercentage = 20m,
            Products = [burgerApril],
        };
        var promotions = new List<Promotion> { activeMatching, activeWrongLine, expiredMatching };
        var request = new GetPromotionsRequest
        {
            Date = "2026-06-15",
            ProductLine = "Combo burgers",
        };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(activeMatching))
            .Returns(new PromotionResponse { Id = activeMatching.Id, Name = activeMatching.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(activeMatching.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetPromotions_WhenAdminAndIncludeAllTrueAndInvalidDate_ShouldNotThrowAndReturnAll()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var active = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Active",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
        };
        var expired = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Expired",
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(-1),
            DiscountPercentage = 20m,
        };
        var future = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Future",
            ValidFrom = today.AddDays(10),
            ValidTo = today.AddDays(20),
            DiscountPercentage = 25m,
        };
        var promotions = new List<Promotion> { active, expired, future };
        var request = new GetPromotionsRequest
        {
            Date = "not-a-date",
            IncludeAll = true,
        };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(It.IsAny<Promotion>()))
            .Returns((Promotion p) => new PromotionResponse { Id = p.Id, Name = p.Name });

        var response = await _service.GetPromotions(request, true);

        Assert.AreEqual(3, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenClientAndIncludeAllTrueAndInvalidDate_ShouldThrowValidationException()
    {
        var request = new GetPromotionsRequest
        {
            Date = "not-a-date",
            IncludeAll = true,
        };

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetPromotions(request, false));
    }

    [TestMethod]
    public async Task GetPromotions_WhenWhitespaceProductLine_ShouldNotApplyLineFilter()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var pastaProduct = new Product { Id = Guid.NewGuid(), Code = "PAST003", Name = "Pasta Bologne", ProductLine = "Pastas" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var pastaPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Pasta Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 15m,
            Products = [pastaProduct],
        };
        var promotions = new List<Promotion> { burgerPromo, pastaPromo };
        var request = new GetPromotionsRequest { ProductLine = "   " };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(It.IsAny<Promotion>()))
            .Returns((Promotion p) => new PromotionResponse { Id = p.Id, Name = p.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(2, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenEmptyProductCode_ShouldNotApplyCodeFilter()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var pastaProduct = new Product { Id = Guid.NewGuid(), Code = "PAST003", Name = "Pasta Bologne", ProductLine = "Pastas" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var pastaPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Pasta Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 15m,
            Products = [pastaProduct],
        };
        var promotions = new List<Promotion> { burgerPromo, pastaPromo };
        var request = new GetPromotionsRequest { ProductCode = string.Empty };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(It.IsAny<Promotion>()))
            .Returns((Promotion p) => new PromotionResponse { Id = p.Id, Name = p.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(2, response.Count);
    }

    [TestMethod]
    public async Task GetPromotions_WhenProductLineHasLeadingTrailingSpaces_ShouldTrimBeforeFiltering()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var burgerProduct = new Product { Id = Guid.NewGuid(), Code = "BURG001", Name = "Combo Burger XL", ProductLine = "Combo burgers" };
        var pastaProduct = new Product { Id = Guid.NewGuid(), Code = "PAST003", Name = "Pasta Bologne", ProductLine = "Pastas" };
        var burgerPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Burger Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 10m,
            Products = [burgerProduct],
        };
        var pastaPromo = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = "Pasta Promo",
            ValidFrom = today.AddDays(-5),
            ValidTo = today.AddDays(5),
            DiscountPercentage = 15m,
            Products = [pastaProduct],
        };
        var promotions = new List<Promotion> { burgerPromo, pastaPromo };
        var request = new GetPromotionsRequest { ProductLine = "  Combo burgers  " };

        _promotionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(
                (Expression<Func<Promotion, bool>> pred, Expression<Func<Promotion, object>>[] _) =>
                    promotions.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(burgerPromo))
            .Returns(new PromotionResponse { Id = burgerPromo.Id, Name = burgerPromo.Name });

        var response = await _service.GetPromotions(request, false);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(burgerPromo.Id, response[0].Id);
    }

    [TestMethod]
    public async Task CreatePromotion_WhenSuccessful_ShouldLogAuditWithKeyFields()
    {
        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(It.IsAny<Promotion>()))
            .Returns((Promotion p) => new PromotionResponse { Id = p.Id, Name = p.Name });

        await _service.CreatePromotion(_validRequest, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Promotion,
            It.IsAny<Guid>(),
            AuditAction.Create,
            "Promotion created. Name: 'Black Friday'.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task CreatePromotion_WhenValidationFails_ShouldNotLogAudit()
    {
        _validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreatePromotionRequest>()))
            .Throws(new ValidationException("name", "name is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.CreatePromotion(_validRequest, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenFieldChanges_ShouldLogAuditWithDiffDescription()
    {
        var id = Guid.NewGuid();
        var existing = new Promotion
        {
            Id = id,
            Name = "Old Name",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 8, 31),
            DiscountPercentage = 15m,
        };
        var request = new UpdatePromotionRequest
        {
            Name = "New Name",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-09-30",
            DiscountPercentage = 20m,
        };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(existing);

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(existing))
            .Returns(new PromotionResponse { Id = id });

        await _service.UpdatePromotion(id, request, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Promotion,
            id,
            AuditAction.Update,
            "Promotion updated. Name: 'Old Name' -> 'New Name'; ValidTo: 2026-08-31 -> 2026-09-30; DiscountPercentage: 15 -> 20.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenAllFieldsChange_ShouldLogEachFieldChange()
    {
        var id = Guid.NewGuid();
        var existing = new Promotion
        {
            Id = id,
            Name = "Old",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 6, 30),
            DiscountPercentage = 10m,
        };
        var request = new UpdatePromotionRequest
        {
            Name = "New",
            ValidFrom = "2026-07-01",
            ValidTo = "2026-07-31",
            DiscountPercentage = 25m,
        };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(existing);

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(existing))
            .Returns(new PromotionResponse { Id = id });

        await _service.UpdatePromotion(id, request, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Promotion,
            id,
            AuditAction.Update,
            "Promotion updated. Name: 'Old' -> 'New'; ValidFrom: 2026-06-01 -> 2026-07-01; ValidTo: 2026-06-30 -> 2026-07-31; DiscountPercentage: 10 -> 25.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenNoFieldChanges_ShouldLogNoChangesDescription()
    {
        var id = Guid.NewGuid();
        var existing = new Promotion
        {
            Id = id,
            Name = "Black Friday",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 8, 31),
            DiscountPercentage = 15m,
        };
        var request = new UpdatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(existing);

        _mapperMock
            .Setup(m => m.Map<PromotionResponse>(existing))
            .Returns(new PromotionResponse { Id = id });

        await _service.UpdatePromotion(id, request, _currentUser);

        _auditLogServiceMock.Verify(a => a.Log(
            AuditedEntity.Promotion,
            id,
            AuditAction.Update,
            "Promotion updated. No field changes detected.",
            _currentUser), Times.Once);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenValidationFails_ShouldNotLogAudit()
    {
        var id = Guid.NewGuid();

        _validatorMock
            .Setup(v => v.ValidateForUpdate(It.IsAny<UpdatePromotionRequest>()))
            .Throws(new ValidationException("name", "name is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.UpdatePromotion(id, new UpdatePromotionRequest(), _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdatePromotion_WhenPromotionNotFound_ShouldNotLogAudit()
    {
        var id = Guid.NewGuid();

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Throws(new EntityNotFoundException("Promotion", id.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.UpdatePromotion(id, new UpdatePromotionRequest
            {
                Name = "X",
                ValidFrom = "2026-06-01",
                ValidTo = "2026-08-31",
                DiscountPercentage = 10m,
            }, _currentUser));

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task AssociateProduct_WhenSuccessful_ShouldNotLogAudit()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var promotion = new Promotion { Id = promotionId, Name = "Black Friday", DiscountPercentage = 15m };
        var product = new Product { Id = productId, Code = "BURG001", Name = "Combo Burger XL" };
        var request = new AssociateProductRequest { ProductId = productId };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(product);

        _mapperMock
            .Setup(m => m.Map<PromotionWithProductsResponse>(promotion))
            .Returns(new PromotionWithProductsResponse { Id = promotionId });

        await _service.AssociateProduct(promotionId, request);

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task DisassociateProduct_WhenSuccessful_ShouldNotLogAudit()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Code = "BURG001" };
        var promotion = new Promotion { Id = promotionId, Products = [product] };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>(), It.IsAny<Expression<Func<Promotion, object>>[]>()))
            .Returns(promotion);

        await _service.DisassociateProduct(promotionId, productId);

        _auditLogServiceMock.Verify(a => a.Log(
            It.IsAny<AuditedEntity>(), It.IsAny<Guid>(), It.IsAny<AuditAction>(),
            It.IsAny<string>(), It.IsAny<User>()), Times.Never);
    }
}
