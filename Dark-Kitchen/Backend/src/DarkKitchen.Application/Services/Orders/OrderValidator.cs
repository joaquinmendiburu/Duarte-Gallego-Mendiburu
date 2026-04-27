using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Orders;

public sealed class OrderValidator : ValidatorBase, IOrderValidator
{
    private static readonly HashSet<string> ValidDeliveryTypes = ["express", "24hs"];

    public void ValidateForCreation(CreateOrderRequest request)
    {
        ValidateDeliveryType(request.DeliveryType);
        ValidateAddress(request.Address);
        ValidateItems(request.Items);
    }

    private void ValidateDeliveryType(string? deliveryType)
    {
        ValidateNullOrEmpty(deliveryType, "deliveryType");
        if (!ValidDeliveryTypes.Contains(deliveryType!))
        {
            throw new ValidationException("deliveryType", "deliveryType must be 'express' or '24hs'");
        }
    }

    private void ValidateAddress(AddressRequest? address)
    {
        if (address is null)
        {
            throw new ValidationException("address", "address is required");
        }

        ValidateNullOrEmpty(address.Street, "address.street");
        ValidateNullOrEmpty(address.DoorNumber, "address.doorNumber");
    }

    private void ValidateItems(List<OrderItemRequest>? items)
    {
        if (items is null || items.Count == 0)
        {
            throw new ValidationException("items", "items must have at least one element");
        }

        foreach (var item in items)
        {
            ValidateItem(item);
        }

        if (HasDuplicateProductCodes(items))
        {
            throw new ValidationException("items", "items cannot contain duplicate productCodes");
        }
    }

    private void ValidateItem(OrderItemRequest item)
    {
        ValidateNullOrEmpty(item.ProductCode, "items[].productCode");
        if (item.Quantity <= 0)
        {
            throw new ValidationException("items[].quantity", "items[].quantity must be greater than 0");
        }
    }

    private static bool HasDuplicateProductCodes(List<OrderItemRequest> items) =>
        items.GroupBy(i => i.ProductCode).Any(g => g.Count() > 1);
}