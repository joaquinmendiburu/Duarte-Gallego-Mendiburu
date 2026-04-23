using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Promotions;

public sealed class PromotionValidator : ValidatorBase, IPromotionValidator
{
    public void ValidateForCreation(CreatePromotionRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");
        var vf = ValidateDateFormat(request.ValidFrom, "validFrom");
        var vt = ValidateDateFormat(request.ValidTo, "validTo");

        if (vt < vf)
        {
            throw new ValidationException("validTo", "El campo validTo debe ser mayor o igual a validFrom");
        }
    }

    public void ValidateForUpdate(UpdatePromotionRequest request)
    {
        throw new NotImplementedException();
    }
}
