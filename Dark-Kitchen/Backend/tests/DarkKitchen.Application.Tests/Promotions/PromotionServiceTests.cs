using AutoMapper;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Promotions;

[TestClass]
public class PromotionServiceTests
{
    private Mock<IRepository<Promotion>> _promotionRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IPromotionValidator> _validatorMock = null!;
    private IPromotionService _service = null!;
    private CreatePromotionRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _promotionRepositoryMock = new Mock<IRepository<Promotion>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IPromotionValidator>();
        _service = new PromotionService(
            _promotionRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object
        );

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
                    }
            );

        var response = await _service.CreatePromotion(_validRequest);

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
            _service.CreatePromotion(_validRequest)
        );

        _promotionRepositoryMock.Verify(r => r.Add(It.IsAny<Promotion>()), Times.Never);
    }
}
