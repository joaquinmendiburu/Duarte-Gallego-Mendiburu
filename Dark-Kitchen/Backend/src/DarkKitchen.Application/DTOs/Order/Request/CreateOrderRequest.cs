namespace DarkKitchen.Application.DTOs.Order.Request;

public class CreateOrderRequest
{
    public string? DeliveryType { get; set; }
    public AddressRequest? Address { get; set; }
    public List<OrderItemRequest>? Items { get; set; }
}
