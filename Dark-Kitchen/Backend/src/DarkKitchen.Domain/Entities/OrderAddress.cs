namespace DarkKitchen.Domain.Entities;

public sealed class OrderAddress
{
    public string Street { get; set; } = string.Empty;
    public string DoorNumber { get; set; } = string.Empty;
    public string? Apartment { get; set; }
}
