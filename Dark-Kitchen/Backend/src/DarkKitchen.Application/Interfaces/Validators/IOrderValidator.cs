using DarkKitchen.Application.DTOs.Order.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IOrderValidator
{
    void ValidateForCreation(CreateOrderRequest request);
}
