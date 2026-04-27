using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public string DeliveryType { get; set; } = string.Empty;
    public OrderAddress Address { get; set; } = new();
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public List<OrderItem> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal SubtotalAfterDiscount { get; set; }
    public decimal Iva { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public void TransitionTo(OrderStatus targetStatus)
    {
        Status = targetStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
