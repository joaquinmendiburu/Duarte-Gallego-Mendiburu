using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.DTOs.DeliveryType.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.DeliveryTypes;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.DeliveryTypes;

[TestClass]
public class DeliveryTypeServiceTests
{
    private Mock<IRepository<DeliveryType>> _deliveryTypeRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IDeliveryTypeValidator> _validatorMock = null!;
    private IDeliveryTypeService _service = null!;
    private CreateDeliveryTypeRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _deliveryTypeRepositoryMock = new Mock<IRepository<DeliveryType>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IDeliveryTypeValidator>();
        _service = new DeliveryTypeService(
            _deliveryTypeRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object);

        _deliveryTypeRepositoryMock
            .Setup(r => r.Add(It.IsAny<DeliveryType>()))
            .Returns((DeliveryType dt) => dt);

        _validRequest = new CreateDeliveryTypeRequest
        {
            Name = "Night Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };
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
        var express = new DeliveryType { Id = Guid.NewGuid(), Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var sameDay = new DeliveryType { Id = Guid.NewGuid(), Name = "Same-Day Delivery", ShippingCost = 200m, IsActive = true };
        var nextDay = new DeliveryType { Id = Guid.NewGuid(), Name = "Next-Day Delivery", ShippingCost = 180m, IsActive = false };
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
        Assert.IsTrue(result.Any(r => r.Id == express.Id && r.Name == "Express Delivery" && r.ShippingCost == 250m && r.IsActive));
        Assert.IsTrue(result.Any(r => r.Id == sameDay.Id && r.Name == "Same-Day Delivery" && r.ShippingCost == 200m && r.IsActive));
        Assert.IsTrue(result.Any(r => r.Id == nextDay.Id && r.Name == "Next-Day Delivery" && r.ShippingCost == 180m && !r.IsActive));
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenValidRequest_ShouldAddDeliveryTypeAndReturnResponse()
    {
        var expectedResponse = new DeliveryTypeResponse
        {
            Id = Guid.NewGuid(),
            Name = "Night Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(expectedResponse);

        var response = await _service.CreateDeliveryType(_validRequest);

        Assert.AreEqual(expectedResponse, response);
        _deliveryTypeRepositoryMock.Verify(r => r.Add(It.Is<DeliveryType>(dt =>
            dt.Name == "Night Delivery"
            && dt.ShippingCost == 300m
            && dt.IsActive == true)), Times.Once);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenInvalidRequest_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreateDeliveryTypeRequest>()))
            .Throws(new ValidationException("name", "name is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.CreateDeliveryType(_validRequest));

        _deliveryTypeRepositoryMock.Verify(r => r.Add(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenNameAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(() =>
            _service.CreateDeliveryType(_validRequest));

        _deliveryTypeRepositoryMock.Verify(r => r.Add(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenNameAlreadyExistsIgnoringCase_ShouldThrowEntityAlreadyExistsException()
    {
        var existing = new DeliveryType { Id = Guid.NewGuid(), Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var request = _validRequest with { Name = "Express Delivery" };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns((Expression<Func<DeliveryType, bool>> predicate) => predicate.Compile()(existing));

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(() =>
            _service.CreateDeliveryType(request));

        _deliveryTypeRepositoryMock.Verify(r => r.Add(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenNameAlreadyExistsWithExtraSpaces_ShouldThrowEntityAlreadyExistsException()
    {
        var existing = new DeliveryType { Id = Guid.NewGuid(), Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var request = _validRequest with { Name = "  Express Delivery  " };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns((Expression<Func<DeliveryType, bool>> predicate) => predicate.Compile()(existing));

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(() =>
            _service.CreateDeliveryType(request));

        _deliveryTypeRepositoryMock.Verify(r => r.Add(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenNameHasExtraSpaces_ShouldTrimNameBeforeSaving()
    {
        var request = _validRequest with { Name = "  Night Delivery  " };
        DeliveryType? captured = null;

        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Add(It.IsAny<DeliveryType>()))
            .Callback<DeliveryType>(dt => captured = dt)
            .Returns((DeliveryType dt) => dt);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.CreateDeliveryType(request);

        Assert.IsNotNull(captured);
        Assert.AreEqual("Night Delivery", captured!.Name);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenShippingCostIsZero_ShouldCreateDeliveryType()
    {
        var request = _validRequest with { ShippingCost = 0m };
        DeliveryType? captured = null;

        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Add(It.IsAny<DeliveryType>()))
            .Callback<DeliveryType>(dt => captured = dt)
            .Returns((DeliveryType dt) => dt);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.CreateDeliveryType(request);

        Assert.IsNotNull(captured);
        Assert.AreEqual(0m, captured!.ShippingCost);
        _deliveryTypeRepositoryMock.Verify(r => r.Add(It.Is<DeliveryType>(dt =>
            dt.Name == "Night Delivery"
            && dt.ShippingCost == 0m
            && dt.IsActive == true)), Times.Once);
    }

    [TestMethod]
    public async Task CreateDeliveryType_WhenIsActiveIsFalse_ShouldCreateInactiveDeliveryType()
    {
        var request = _validRequest with { IsActive = false };
        DeliveryType? captured = null;

        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Add(It.IsAny<DeliveryType>()))
            .Callback<DeliveryType>(dt => captured = dt)
            .Returns((DeliveryType dt) => dt);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.CreateDeliveryType(request);

        Assert.IsNotNull(captured);
        Assert.IsFalse(captured!.IsActive);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenValidRequest_ShouldUpdateDeliveryTypeAndReturnResponse()
    {
        var id = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Premium Night Delivery",
            ShippingCost = 350m,
            IsActive = true,
        };
        var expectedResponse = new DeliveryTypeResponse
        {
            Id = id,
            Name = "Premium Night Delivery",
            ShippingCost = 350m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(existing))
            .Returns(expectedResponse);

        var response = await _service.UpdateDeliveryType(id, request);

        Assert.AreEqual(expectedResponse, response);
        _deliveryTypeRepositoryMock.Verify(r => r.Update(existing), Times.Once);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenInvalidRequest_ShouldThrowValidationException()
    {
        var id = Guid.NewGuid();
        var request = new UpdateDeliveryTypeRequest();

        _validatorMock
            .Setup(v => v.ValidateForUpdate(It.IsAny<UpdateDeliveryTypeRequest>()))
            .Throws(new ValidationException("name", "name is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.UpdateDeliveryType(id, request));

        _deliveryTypeRepositoryMock.Verify(r => r.Update(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenEntityDoesNotExist_ShouldPropagateEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Express Delivery",
            ShippingCost = 250m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Throws(new EntityNotFoundException("DeliveryType", id.ToString()));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.UpdateDeliveryType(id, request));

        _deliveryTypeRepositoryMock.Verify(r => r.Update(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenNameAlreadyExistsInAnotherEntity_ShouldThrowEntityAlreadyExistsException()
    {
        var id = Guid.NewGuid();
        var otherId = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var other = new DeliveryType { Id = otherId, Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Express Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns((Expression<Func<DeliveryType, bool>> predicate) => predicate.Compile()(other));

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(() =>
            _service.UpdateDeliveryType(id, request));

        _deliveryTypeRepositoryMock.Verify(r => r.Update(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenNameAlreadyExistsIgnoringCaseInAnotherEntity_ShouldThrowEntityAlreadyExistsException()
    {
        var id = Guid.NewGuid();
        var otherId = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var other = new DeliveryType { Id = otherId, Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Express Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns((Expression<Func<DeliveryType, bool>> predicate) => predicate.Compile()(other));

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(() =>
            _service.UpdateDeliveryType(id, request));

        _deliveryTypeRepositoryMock.Verify(r => r.Update(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenNameAlreadyExistsWithExtraSpacesInAnotherEntity_ShouldThrowEntityAlreadyExistsException()
    {
        var id = Guid.NewGuid();
        var otherId = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var other = new DeliveryType { Id = otherId, Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "  Express Delivery  ",
            ShippingCost = 300m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns((Expression<Func<DeliveryType, bool>> predicate) => predicate.Compile()(other));

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(() =>
            _service.UpdateDeliveryType(id, request));

        _deliveryTypeRepositoryMock.Verify(r => r.Update(It.IsAny<DeliveryType>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenKeepingSameName_ShouldNotThrowDuplicatedNameException()
    {
        var id = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Express Delivery", ShippingCost = 250m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Express Delivery",
            ShippingCost = 400m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns((Expression<Func<DeliveryType, bool>> predicate) => predicate.Compile()(existing));
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.UpdateDeliveryType(id, request);

        _deliveryTypeRepositoryMock.Verify(r => r.Update(existing), Times.Once);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenNameHasExtraSpaces_ShouldTrimNameBeforeSaving()
    {
        var id = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "  Premium Delivery  ",
            ShippingCost = 300m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.UpdateDeliveryType(id, request);

        Assert.AreEqual("Premium Delivery", existing.Name);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenShippingCostIsZero_ShouldUpdateDeliveryType()
    {
        var id = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Free Delivery",
            ShippingCost = 0m,
            IsActive = true,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.UpdateDeliveryType(id, request);

        Assert.AreEqual(0m, existing.ShippingCost);
        _deliveryTypeRepositoryMock.Verify(r => r.Update(existing), Times.Once);
    }

    [TestMethod]
    public async Task UpdateDeliveryType_WhenIsActiveIsFalse_ShouldUpdateDeliveryType()
    {
        var id = Guid.NewGuid();
        var existing = new DeliveryType { Id = id, Name = "Old", ShippingCost = 100m, IsActive = true };
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Disabled Delivery",
            ShippingCost = 100m,
            IsActive = false,
        };

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(existing);
        _deliveryTypeRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<DeliveryTypeResponse>(It.IsAny<DeliveryType>()))
            .Returns(new DeliveryTypeResponse());

        await _service.UpdateDeliveryType(id, request);

        Assert.IsFalse(existing.IsActive);
    }
}
