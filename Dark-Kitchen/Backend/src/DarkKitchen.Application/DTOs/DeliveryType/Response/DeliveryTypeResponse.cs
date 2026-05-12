namespace DarkKitchen.Application.DTOs.DeliveryType.Response;

public record DeliveryTypeResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal ShippingCost { get; init; }
    public bool IsActive { get; init; }
}
