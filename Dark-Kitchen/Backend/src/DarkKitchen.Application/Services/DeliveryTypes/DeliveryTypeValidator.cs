using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.DeliveryTypes;

public sealed class DeliveryTypeValidator : ValidatorBase, IDeliveryTypeValidator
{
    public void ValidateForCreation(CreateDeliveryTypeRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");
        ValidateShippingCost(request.ShippingCost);
    }

    public void ValidateForUpdate(UpdateDeliveryTypeRequest request)
    {
        ValidateNullOrEmpty(request.Name, "name");
        ValidateShippingCost(request.ShippingCost);
    }

    private static void ValidateShippingCost(decimal shippingCost)
    {
        if(shippingCost < 0)
        {
            throw new ValidationException("shippingCost", "ShippingCost cannot be negative");
        }
    }
}
