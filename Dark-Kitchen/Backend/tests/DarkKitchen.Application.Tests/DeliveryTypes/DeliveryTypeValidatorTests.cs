using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.Services.DeliveryTypes;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.DeliveryTypes;

[TestClass]
public class DeliveryTypeValidatorTests
{
    private DeliveryTypeValidator _validator = null!;
    private CreateDeliveryTypeRequest _validRequest = null!;
    private UpdateDeliveryTypeRequest _validUpdateRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new DeliveryTypeValidator();
        _validRequest = new CreateDeliveryTypeRequest
        {
            Name = "Night Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };
        _validUpdateRequest = new UpdateDeliveryTypeRequest
        {
            Name = "Night Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };
    }

    [TestMethod]
    public void ValidateForCreation_WhenNameIsNull_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = null! };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForCreation_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForCreation_WhenNameIsWhitespace_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = "   " };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForCreation_WhenShippingCostIsNegative_ShouldThrowValidationException()
    {
        var request = _validRequest with { ShippingCost = -1m };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request));

        Assert.AreEqual("shippingCost", ex.Field);
    }

    [TestMethod]
    public void ValidateForCreation_WhenShippingCostIsZero_ShouldNotThrow()
    {
        var request = _validRequest with { ShippingCost = 0m };

        _validator.ValidateForCreation(request);
    }

    [TestMethod]
    public void ValidateForCreation_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenNameIsNull_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Name = null! };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForUpdate(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Name = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForUpdate(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenNameIsWhitespace_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Name = "   " };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForUpdate(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenShippingCostIsNegative_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { ShippingCost = -1m };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForUpdate(request));

        Assert.AreEqual("shippingCost", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenShippingCostIsZero_ShouldNotThrow()
    {
        var request = _validUpdateRequest with { ShippingCost = 0m };

        _validator.ValidateForUpdate(request);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForUpdate(_validUpdateRequest);
    }
}
