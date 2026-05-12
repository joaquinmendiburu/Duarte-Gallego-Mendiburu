using DarkKitchen.Application.DTOs.DeliveryType.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IDeliveryTypeValidator
{
    void ValidateForCreation(CreateDeliveryTypeRequest request);
    void ValidateForUpdate(UpdateDeliveryTypeRequest request);
}
