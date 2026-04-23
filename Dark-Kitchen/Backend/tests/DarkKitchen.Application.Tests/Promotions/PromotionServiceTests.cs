using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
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

        var response = await _service.UpdatePromotion(id, request);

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
            _service.UpdatePromotion(id, new UpdatePromotionRequest())
        );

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
            _service.UpdatePromotion(id, new UpdatePromotionRequest())
        );

        _promotionRepositoryMock.Verify(r => r.Update(It.IsAny<Promotion>()), Times.Never);
    }
}
