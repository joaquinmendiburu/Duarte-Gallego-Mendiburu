namespace DarkKitchen.Application.DTOs.DeliveryType.Request;

public sealed record UpdateDeliveryTypeRequest
{
    public string Name { get; init; } = string.Empty;
    public decimal ShippingCost { get; init; }
    public bool IsActive { get; init; } = true;
}
