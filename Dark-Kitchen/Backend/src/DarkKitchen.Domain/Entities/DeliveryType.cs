namespace DarkKitchen.Domain.Entities;

public sealed class DeliveryType
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal ShippingCost { get; set; }
    public bool IsActive { get; set; } = true;
}
