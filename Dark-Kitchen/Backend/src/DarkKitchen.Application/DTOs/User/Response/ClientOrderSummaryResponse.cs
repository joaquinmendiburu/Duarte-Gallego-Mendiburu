using DarkKitchen.Application.DTOs.Order.Response;

namespace DarkKitchen.Application.DTOs.User.Response;

public class ClientOrderSummaryResponse
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string DeliveryType { get; set; } = string.Empty;
    public OrderClientBasicResponse Client { get; set; } = new();
    public AddressResponse Address { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal SubtotalAfterDiscount { get; set; }
    public decimal Iva { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
    public int TotalProducts { get; set; }
}
