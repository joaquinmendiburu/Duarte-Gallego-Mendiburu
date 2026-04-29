namespace DarkKitchen.Application.DTOs.Order.Response;

public class OrderSummaryResponse
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = string.Empty;
    public OrderClientFullResponse Client { get; set; } = new();
    public AddressResponse Address { get; set; } = new();
    public List<OrderItemSummaryResponse> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal SubtotalAfterDiscount { get; set; }
    public decimal Iva { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
}
