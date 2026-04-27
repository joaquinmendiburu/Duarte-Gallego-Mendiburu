namespace DarkKitchen.Application.DTOs.Order.Request;

public class AddressRequest
{
    public string? Street { get; set; }
    public string? DoorNumber { get; set; }
    public string? Apartment { get; set; }
}
