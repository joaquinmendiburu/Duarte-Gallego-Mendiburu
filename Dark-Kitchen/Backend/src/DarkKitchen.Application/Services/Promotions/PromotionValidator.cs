using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Promotions;

public sealed class PromotionValidator : ValidatorBase, IPromotionValidator
{
    public void ValidateForCreation(CreatePromotionRequest request)
    {
        ValidateCommonFields(
            request.Name,
            request.ValidFrom,
            request.ValidTo,
            request.DiscountPercentage);
    }

    public void ValidateForUpdate(UpdatePromotionRequest request)
    {
        ValidateCommonFields(
            request.Name,
            request.ValidFrom,
            request.ValidTo,
            request.DiscountPercentage);
    }

    private void ValidateCommonFields(
        string name,
        string validFrom,
        string validTo,
        decimal discountPercentage)
    {
        ValidateNullOrEmpty(name, "name");
        var parsedValidFrom = ValidateDateFormat(validFrom, "validFrom");
        var parsedValidTo = ValidateDateFormat(validTo, "validTo");

        if(parsedValidTo < parsedValidFrom)
        {
            throw new ValidationException(
                "validTo",
                "ValidTo must be greater than or equal to ValidFrom");
        }

        ValidateDiscountPercentage(discountPercentage);
    }

    private static void ValidateDiscountPercentage(decimal value)
    {
        if(value <= 0)
        {
            throw new ValidationException(
                "discountPercentage",
                "DiscountPercentage must be greater than 0");
        }

        if(value > 100)
        {
            throw new ValidationException(
                "discountPercentage",
                "DiscountPercentage must be less than or equal to 100");
        }
    }
}
