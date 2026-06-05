using DarkKitchen.Application.DTOs.PromotionProduct.Request;
using DarkKitchen.Application.DTOs.PromotionProduct.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class PromotionProductsControllerTests
{
    private Mock<IPromotionProductService> _promotionProductServiceMock = null!;
    private PromotionProductsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _promotionProductServiceMock = new Mock<IPromotionProductService>();
        _controller = new PromotionProductsController(_promotionProductServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        var request = new CreatePromotionProductRequest { PromotionId = Guid.NewGuid(), ProductId = Guid.NewGuid() };
        var expectedResponse = new PromotionProductResponse { Id = Guid.NewGuid(), PromotionId = request.PromotionId, ProductId = request.ProductId };

        _promotionProductServiceMock
            .Setup(s => s.AssociateAsync(request))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.AssociateProduct(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }

    [TestMethod]
    public async Task Post_WhenPromotionOrProductNotFound_ShouldThrowEntityNotFoundException()
    {
        var request = new CreatePromotionProductRequest { PromotionId = Guid.NewGuid(), ProductId = Guid.NewGuid() };

        _promotionProductServiceMock
            .Setup(s => s.AssociateAsync(request))
            .ThrowsAsync(new EntityNotFoundException("Promotion", request.PromotionId.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _controller.AssociateProduct(request));
    }

    [TestMethod]
    public async Task Post_WhenProductAlreadyAssociated_ShouldThrowEntityAlreadyAssociatedException()
    {
        var request = new CreatePromotionProductRequest { PromotionId = Guid.NewGuid(), ProductId = Guid.NewGuid() };

        _promotionProductServiceMock
            .Setup(s => s.AssociateAsync(request))
            .ThrowsAsync(new EntityAlreadyAssociatedException("BURG001"));

        await Assert.ThrowsExceptionAsync<EntityAlreadyAssociatedException>(() =>
            _controller.AssociateProduct(request));
    }

    [TestMethod]
    public async Task Delete_WhenValidRequest_ShouldReturnNoContent()
    {
        var id = Guid.NewGuid();

        _promotionProductServiceMock
            .Setup(s => s.DisassociateAsync(id))
            .Returns(Task.CompletedTask);

        var result = await _controller.DisassociateProduct(id);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task Delete_WhenRelationNotFound_ShouldThrowRelationNotFoundException()
    {
        var id = Guid.NewGuid();

        _promotionProductServiceMock
            .Setup(s => s.DisassociateAsync(id))
            .ThrowsAsync(new RelationNotFoundException("Promotion, product, or association between them was not found"));

        await Assert.ThrowsExceptionAsync<RelationNotFoundException>(() =>
            _controller.DisassociateProduct(id));
    }
}
