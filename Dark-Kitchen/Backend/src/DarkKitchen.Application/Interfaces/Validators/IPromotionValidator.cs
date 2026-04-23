using DarkKitchen.Application.DTOs.Promotion.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IPromotionValidator
{
    void ValidateForCreation(CreatePromotionRequest request);
    void ValidateForUpdate(UpdatePromotionRequest request);
}
