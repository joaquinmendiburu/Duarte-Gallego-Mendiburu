using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Promotions;

public sealed class PromotionValidator : ValidatorBase, IPromotionValidator
{
    public void ValidateForCreation(CreatePromotionRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");
        var validFrom = ValidateDateFormat(request.ValidFrom, "validFrom");
        var validTo = ValidateDateFormat(request.ValidTo, "validTo");

        if (validTo < validFrom)
        {
            throw new ValidationException(
                "validTo",
                "El campo validTo debe ser mayor o igual a validFrom"
            );
        }

        ValidateDiscountPercentage(request.DiscountPercentage);
    }

    public void ValidateForUpdate(UpdatePromotionRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");
        var validFrom = ValidateDateFormat(request.ValidFrom, "validFrom");
        var validTo = ValidateDateFormat(request.ValidTo, "validTo");

        if (validTo < validFrom)
        {
            throw new ValidationException(
                "validTo",
                "El campo validTo debe ser mayor o igual a validFrom"
            );
        }

        ValidateDiscountPercentage(request.DiscountPercentage);
    }

    private static void ValidateDiscountPercentage(decimal value)
    {
        if (value <= 0)
        {
            throw new ValidationException(
                "discountPercentage",
                "El campo discountPercentage debe ser mayor a 0"
            );
        }

        if (value > 100)
        {
            throw new ValidationException(
                "discountPercentage",
                "El campo discountPercentage debe ser menor o igual a 100"
            );
        }
    }
}
