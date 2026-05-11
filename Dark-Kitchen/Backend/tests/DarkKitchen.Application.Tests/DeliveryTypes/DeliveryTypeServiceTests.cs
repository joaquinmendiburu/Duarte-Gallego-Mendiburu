using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.DeliveryType.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.DeliveryTypes;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.DeliveryTypes;

[TestClass]
public class DeliveryTypeServiceTests
{
    private Mock<IRepository<DeliveryType>> _deliveryTypeRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private IDeliveryTypeService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _deliveryTypeRepositoryMock = new Mock<IRepository<DeliveryType>>();
        _mapperMock = new Mock<IMapper>();
        _service = new DeliveryTypeService(_deliveryTypeRepositoryMock.Object, _mapperMock.Object);
    }

    [TestMethod]
    public async Task GetDeliveryTypes_WhenNoDeliveryTypesExist_ShouldReturnEmptyList()
    {
        _deliveryTypeRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<DeliveryType, bool>>>(), It.IsAny<Expression<Func<DeliveryType, object>>[]>()))
            .Returns([]);

        var result = await _service.GetDeliveryTypes();

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public async Task GetDeliveryTypes_WhenDeliveryTypesExist_ShouldReturnAllDeliveryTypes()
    {
        var express = new DeliveryType { Id = Guid.NewGuid(), Name = "Envío express", ShippingCost = 250m, IsActive = true };
        var sameDay = new DeliveryType { Id = Guid.NewGuid(), Name = "Envío en el día", ShippingCost = 200m, IsActive = true };
        var nextDay = new DeliveryType { Id = Guid.NewGuid(), Name = "Envío día siguiente", ShippingCost = 180m, IsActive = false };
        var deliveryTypes = new List<DeliveryType> { express, sameDay, nextDay };

        _deliveryTypeRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<DeliveryType, bool>>>(), It.IsAny<Expression<Func<DeliveryType, object>>[]>()))
            .Returns(deliveryTypes);

        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns((DeliveryType dt) => new DeliveryTypeResponse
            {
                Id = dt.Id,
                Name = dt.Name,
                ShippingCost = dt.ShippingCost,
                IsActive = dt.IsActive,
            });

        var result = await _service.GetDeliveryTypes();

        Assert.AreEqual(3, result.Count);
        Assert.IsTrue(result.Any(r => r.Id == express.Id && r.Name == "Envío express" && r.ShippingCost == 250m && r.IsActive));
        Assert.IsTrue(result.Any(r => r.Id == sameDay.Id && r.Name == "Envío en el día" && r.ShippingCost == 200m && r.IsActive));
        Assert.IsTrue(result.Any(r => r.Id == nextDay.Id && r.Name == "Envío día siguiente" && r.ShippingCost == 180m && !r.IsActive));
    }
}
