using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.Interfaces.Validators;

namespace DarkKitchen.Application.Services.Promotions;

public sealed class PromotionValidator : ValidatorBase, IPromotionValidator
{
    public void ValidateForCreation(CreatePromotionRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");
        ValidateDateFormat(request.ValidFrom, "validFrom");
        ValidateDateFormat(request.ValidTo, "validTo");
    }

    public void ValidateForUpdate(UpdatePromotionRequest request)
    {
        throw new NotImplementedException();
    }
}
