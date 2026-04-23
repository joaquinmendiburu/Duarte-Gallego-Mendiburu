using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.Promotions;

[TestClass]
public class PromotionValidatorTests
{
    [TestMethod]
    public void Validate_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var validator = new PromotionValidator();
        var request = new CreatePromotionRequest
        {
            Name = string.Empty,
            ValidFrom = "2026-06-01",
            ValidTo = "2026-08-31",
            DiscountPercentage = 15m
        };

        var ex = Assert.ThrowsException<ValidationException>(
            () => validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }
}
