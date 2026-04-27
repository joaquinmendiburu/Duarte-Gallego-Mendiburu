using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Orders;

public sealed class OrderValidator : ValidatorBase, IOrderValidator
{
  public void ValidateForCreation(CreateOrderRequest request)
  {
    ValidateNullOrEmpty(request.DeliveryType, "deliveryType");
    if(request.DeliveryType != "express" && request.DeliveryType != "24hs")
    {
      throw new ValidationException("deliveryType", "El campo deliveryType debe ser 'express' o '24hs'");
    }

    if(request.Address is null)
    {
      throw new ValidationException("address", "El campo address es requerido");
    }

    ValidateNullOrEmpty(request.Address.Street, "address.street");
    ValidateNullOrEmpty(request.Address.DoorNumber, "address.doorNumber");
    if(request.Items is null || request.Items.Count == 0)
    {
      throw new ValidationException("items", "El campo items debe tener al menos un elemento");
    }

    foreach(var item in request.Items)
    {
      ValidateNullOrEmpty(item.ProductCode, "items[].productCode");
      if(item.Quantity <= 0)
      {
        throw new ValidationException("items[].quantity", "El campo items[].quantity debe ser mayor a 0");
      }
    }

    var duplicates = request.Items
    .GroupBy(i => i.ProductCode)
    .Any(g => g.Count() > 1);
    if(duplicates)
    {
      throw new ValidationException("items", "El pedido no puede contener productCodes duplicados");
    }
  }
}
