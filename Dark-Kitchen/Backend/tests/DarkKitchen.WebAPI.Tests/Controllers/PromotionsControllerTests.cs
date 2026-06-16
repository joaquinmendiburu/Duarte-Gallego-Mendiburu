using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.WebAPI.Controllers;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class PromotionsControllerTests
{
    private Mock<IPromotionService> _promotionServiceMock = null!;
    private PromotionsController _controller = null!;
    private CreatePromotionRequest _validRequest = null!;
    private User _currentUser = null!;

    [TestInitialize]
    public void Setup()
    {
        _promotionServiceMock = new Mock<IPromotionService>();
        _currentUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@darkkitchen.com",
            Role = Roles.Admin
        };
        _controller = new PromotionsController(_promotionServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    Items = { [Item.UserLogged] = _currentUser }
                }
            },
        };
        _validRequest = new CreatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        var expectedResponse = new PromotionResponse
        {
            Id = Guid.NewGuid(),
            Name = "Black Friday",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 8, 31),
            DiscountPercentage = 15m,
        };

        _promotionServiceMock
            .Setup(s => s.CreatePromotion(It.IsAny<CreatePromotionRequest>(), It.IsAny<User>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.CreatePromotion(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }

    [TestMethod]
    public async Task Put_WhenValidRequest_ShouldReturnOk()
    {
        var id = Guid.NewGuid();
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

        _promotionServiceMock
            .Setup(s => s.UpdatePromotion(id, It.IsAny<UpdatePromotionRequest>(), It.IsAny<User>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.UpdatePromotion(id, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Get_WhenValidRequest_ShouldReturnOk()
    {
        _controller.ControllerContext.HttpContext.Items[Item.UserLogged] = new User
        {
            Role = Roles.Admin,
        };
        var expectedResponse = new List<PromotionResponse>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Black Friday",
                ValidFrom = new DateOnly(2026, 6, 1),
                ValidTo = new DateOnly(2026, 8, 31),
                DiscountPercentage = 15m,
            },
        };

        _promotionServiceMock
            .Setup(s => s.GetPromotions(It.IsAny<GetPromotionsRequest>(), true))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.GetPromotions(new GetPromotionsRequest());

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Get_WhenClient_ShouldPassIsAdminFalseToService()
    {
        _controller.ControllerContext.HttpContext.Items[Item.UserLogged] = new User
        {
            Role = Roles.Client,
        };
        var expectedResponse = new List<PromotionResponse>();

        _promotionServiceMock
            .Setup(s => s.GetPromotions(It.IsAny<GetPromotionsRequest>(), false))
            .ReturnsAsync(expectedResponse);

        var request = new GetPromotionsRequest();
        var result = await _controller.GetPromotions(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
        _promotionServiceMock.Verify(s => s.GetPromotions(request, false), Times.Once);
        _promotionServiceMock.Verify(s => s.GetPromotions(It.IsAny<GetPromotionsRequest>(), true), Times.Never);
    }

    [TestMethod]
    public async Task Get_WhenRequestHasAllFilters_ShouldForwardRequestAsIsToService()
    {
        _controller.ControllerContext.HttpContext.Items[Item.UserLogged] = new User
        {
            Role = Roles.Admin,
        };
        var request = new GetPromotionsRequest
        {
            Date = "2026-04-01",
            ProductLine = "Combo burgers",
            ProductCode = "BURG001",
            IncludeAll = true,
        };

        _promotionServiceMock
            .Setup(s => s.GetPromotions(It.IsAny<GetPromotionsRequest>(), It.IsAny<bool>()))
            .ReturnsAsync([]);

        var result = await _controller.GetPromotions(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        _promotionServiceMock.Verify(
            s => s.GetPromotions(
                It.Is<GetPromotionsRequest>(r =>
                    r.Date == "2026-04-01"
                    && r.ProductLine == "Combo burgers"
                    && r.ProductCode == "BURG001"
                    && r.IncludeAll == true),
                true),
            Times.Once);
    }
}
