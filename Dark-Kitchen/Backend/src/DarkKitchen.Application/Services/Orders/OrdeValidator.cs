using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.Interfaces.Validators;

namespace DarkKitchen.Application.Services.Orders;

public sealed class OrderValidator : ValidatorBase, IOrderValidator
{
    public void ValidateForCreation(CreateOrderRequest request)
    {
    }
}
