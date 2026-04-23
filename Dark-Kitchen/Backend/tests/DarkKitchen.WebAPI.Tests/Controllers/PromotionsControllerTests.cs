using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class PromotionsControllerTests
{
    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        var promotionServiceMock = new Mock<IPromotionService>();
        var controller = new PromotionsController(promotionServiceMock.Object);
        var request = new CreatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };

        var expectedResponse = new PromotionResponse
        {
            Id = Guid.NewGuid(),
            Name = "Black Friday",
            ValidFrom = new DateOnly(2026, 6, 1),
            ValidTo = new DateOnly(2026, 8, 31),
            DiscountPercentage = 15m,
        };

        promotionServiceMock
            .Setup(s => s.CreatePromotion(It.IsAny<CreatePromotionRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await controller.CreatePromotion(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }
}
