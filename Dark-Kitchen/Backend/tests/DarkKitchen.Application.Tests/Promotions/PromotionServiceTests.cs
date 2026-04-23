using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Promotions;

[TestClass]
public class PromotionServiceTests
{
    [TestMethod]
    public async Task CreatePromotion_WhenValidRequest_ShouldReturnPromotionResponse()
    {
        var promotionRepositoryMock = new Mock<IRepository<Promotion>>();
        var mapperMock = new Mock<IMapper>();
        var validatorMock = new Mock<IPromotionValidator>();
        var service = new PromotionService(
            promotionRepositoryMock.Object,
            mapperMock.Object,
            validatorMock.Object
        );
        var request = new CreatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };

        promotionRepositoryMock
            .Setup(r => r.Add(It.IsAny<Promotion>()))
            .Returns((Promotion p) => p);

        mapperMock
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
                    }
            );

        var response = await service.CreatePromotion(request);

        Assert.AreEqual(request.Name, response.Name);
        Assert.AreEqual(request.DiscountPercentage, response.DiscountPercentage);
        promotionRepositoryMock.Verify(r => r.Add(It.IsAny<Promotion>()), Times.Once);
    }
}
