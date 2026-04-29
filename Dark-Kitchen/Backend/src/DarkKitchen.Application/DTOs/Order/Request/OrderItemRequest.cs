namespace DarkKitchen.Application.DTOs.Order.Request;

public class OrderItemRequest
{
    public string? ProductCode { get; set; }
    public int Quantity { get; set; }
}
