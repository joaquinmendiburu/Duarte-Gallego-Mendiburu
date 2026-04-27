namespace DarkKitchen.Application.DTOs.Order.Response;

public class OrderResponse
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string DeliveryType { get; set; } = string.Empty;
    public AddressResponse Address { get; set; } = new();
    public List<OrderItemResponse> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal SubtotalAfterDiscount { get; set; }
    public decimal Iva { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
}
