using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.Promotions;

[TestClass]
public class PromotionValidatorTests
{
    private PromotionValidator _validator = null!;
    private CreatePromotionRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new PromotionValidator();
        _validRequest = new CreatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };
    }

    [TestMethod]
    public void Validate_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenValidFromIsInvalidFormat_ShouldThrowValidationException()
    {
        var request = _validRequest with { ValidFrom = "not-a-date" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("validFrom", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenValidToIsInvalidFormat_ShouldThrowValidationException()
    {
        var request = _validRequest with { ValidTo = "not-a-date" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("validTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenValidToIsBeforeValidFrom_ShouldThrowValidationException()
    {
        var request = _validRequest with { ValidFrom = "2026-08-31", ValidTo = "2026-06-01" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("validTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenValidToEqualsValidFrom_ShouldNotThrow()
    {
        var request = _validRequest with { ValidFrom = "2026-06-01", ValidTo = "2026-06-01" };

        _validator.ValidateForCreation(request);
    }

    [TestMethod]
    public void Validate_WhenDiscountPercentageIsZero_ShouldThrowValidationException()
    {
        var request = _validRequest with { DiscountPercentage = 0m };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("discountPercentage", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDiscountPercentageIsNegative_ShouldThrowValidationException()
    {
        var request = _validRequest with { DiscountPercentage = -1m };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("discountPercentage", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDiscountPercentageExceeds100_ShouldThrowValidationException()
    {
        var request = _validRequest with { DiscountPercentage = 101m };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForCreation(request)
        );

        Assert.AreEqual("discountPercentage", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDiscountPercentageIs100_ShouldNotThrow()
    {
        var request = _validRequest with { DiscountPercentage = 100m };

        _validator.ValidateForCreation(request);
    }

    [TestMethod]
    public void Validate_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenValidRequest_ShouldNotThrow()
    {
        var request = new UpdatePromotionRequest
        {
            Name = "Black Friday",
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m,
        };

        _validator.ValidateForUpdate(request);
    }
}
