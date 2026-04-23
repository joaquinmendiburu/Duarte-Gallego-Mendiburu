using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Promotions;

public sealed class PromotionValidator : ValidatorBase, IPromotionValidator
{
    public void ValidateForCreation(CreatePromotionRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");

        if (!DateOnly.TryParseExact(request.ValidFrom, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
        {
            throw new ValidationException("validFrom", "El campo validFrom debe tener el formato yyyy-MM-dd");
        }
    }

    public void ValidateForUpdate(UpdatePromotionRequest request)
    {
        throw new NotImplementedException();
    }
}
