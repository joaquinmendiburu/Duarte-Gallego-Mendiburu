using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.PromotionProduct.Request;
using DarkKitchen.Application.DTOs.PromotionProduct.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.PromotionProducts;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.PromotionProducts;

[TestClass]
public class PromotionProductServiceTests
{
    private Mock<IRepository<PromotionProduct>> _promotionProductRepositoryMock = null!;
    private Mock<IRepository<Promotion>> _promotionRepositoryMock = null!;
    private Mock<IRepository<Product>> _productRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private IPromotionProductService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _promotionProductRepositoryMock = new Mock<IRepository<PromotionProduct>>();
        _promotionRepositoryMock = new Mock<IRepository<Promotion>>();
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _mapperMock = new Mock<IMapper>();
        _service = new PromotionProductService(
            _promotionProductRepositoryMock.Object,
            _promotionRepositoryMock.Object,
            _productRepositoryMock.Object,
            _mapperMock.Object);
    }

    [TestMethod]
    public async Task AssociateAsync_WhenValidRequest_ShouldReturnPromotionProductResponse()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var promotion = new Promotion { Id = promotionId };
        var product = new Product { Id = productId, Code = "BURG001" };
        var request = new CreatePromotionProductRequest { PromotionId = promotionId, ProductId = productId };
        var expectedResponse = new PromotionProductResponse { Id = Guid.NewGuid(), PromotionId = promotionId, ProductId = productId };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(promotion);

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(product);

        _promotionProductRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<PromotionProduct, bool>>>()))
            .Returns(false);

        _promotionProductRepositoryMock
            .Setup(r => r.Add(It.IsAny<PromotionProduct>()))
            .Returns((PromotionProduct pp) => pp);

        _mapperMock
            .Setup(m => m.Map<PromotionProductResponse>(It.IsAny<PromotionProduct>()))
            .Returns(expectedResponse);

        var response = await _service.AssociateAsync(request);

        Assert.AreEqual(expectedResponse, response);
        _promotionProductRepositoryMock.Verify(r => r.Add(It.Is<PromotionProduct>(pp =>
            pp.PromotionId == promotionId
            && pp.ProductId == productId)), Times.Once);
    }

    [TestMethod]
    public async Task AssociateAsync_WhenPromotionNotFound_ShouldThrowEntityNotFoundException()
    {
        var promotionId = Guid.NewGuid();
        var request = new CreatePromotionProductRequest { PromotionId = promotionId, ProductId = Guid.NewGuid() };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Throws(new EntityNotFoundException("Promotion", promotionId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.AssociateAsync(request));

        _promotionProductRepositoryMock.Verify(r => r.Add(It.IsAny<PromotionProduct>()), Times.Never);
    }

    [TestMethod]
    public async Task AssociateAsync_WhenProductNotFound_ShouldThrowEntityNotFoundException()
    {
        var productId = Guid.NewGuid();
        var request = new CreatePromotionProductRequest { PromotionId = Guid.NewGuid(), ProductId = productId };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(new Promotion());

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Throws(new EntityNotFoundException("Product", productId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.AssociateAsync(request));

        _promotionProductRepositoryMock.Verify(r => r.Add(It.IsAny<PromotionProduct>()), Times.Never);
    }

    [TestMethod]
    public async Task AssociateAsync_WhenProductAlreadyAssociated_ShouldThrowEntityAlreadyAssociatedException()
    {
        var promotionId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var request = new CreatePromotionProductRequest { PromotionId = promotionId, ProductId = productId };

        _promotionRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Promotion, bool>>>()))
            .Returns(new Promotion { Id = promotionId });

        _productRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(new Product { Id = productId, Code = "BURG001" });

        _promotionProductRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<PromotionProduct, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyAssociatedException>(() =>
            _service.AssociateAsync(request));

        _promotionProductRepositoryMock.Verify(r => r.Add(It.IsAny<PromotionProduct>()), Times.Never);
    }

    [TestMethod]
    public async Task DisassociateAsync_WhenValidRequest_ShouldDeletePromotionProduct()
    {
        var id = Guid.NewGuid();
        var promotionProduct = new PromotionProduct(Guid.NewGuid(), Guid.NewGuid());

        _promotionProductRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<PromotionProduct, bool>>>(), It.IsAny<Expression<Func<PromotionProduct, object>>[]>()))
            .Returns([promotionProduct]);

        await _service.DisassociateAsync(id);

        _promotionProductRepositoryMock.Verify(r => r.Delete(promotionProduct), Times.Once);
    }

    [TestMethod]
    public async Task DisassociateAsync_WhenAssociationNotFound_ShouldThrowRelationNotFoundException()
    {
        var id = Guid.NewGuid();

        _promotionProductRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<PromotionProduct, bool>>>(), It.IsAny<Expression<Func<PromotionProduct, object>>[]>()))
            .Returns([]);

        await Assert.ThrowsExceptionAsync<RelationNotFoundException>(() =>
            _service.DisassociateAsync(id));

        _promotionProductRepositoryMock.Verify(r => r.Delete(It.IsAny<PromotionProduct>()), Times.Never);
    }
}
