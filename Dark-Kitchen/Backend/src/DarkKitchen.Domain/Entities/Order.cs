using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.States;

namespace DarkKitchen.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public User Client { get; set; } = null!;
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

    public void TransitionTo(OrderAction action)
    {
        var state = GetState(Status);
        Status = state.TransitionTo(action, Status);
        UpdatedAt = DateTime.UtcNow;
    }

    private static OrderState GetState(OrderStatus status) => status switch
    {
        OrderStatus.Pending => new PendingState(),
        OrderStatus.Prepared => new PreparedState(),
        OrderStatus.Cancelled => new CancelledState(),
        OrderStatus.InTransit => new InTransitState(),
        OrderStatus.Delivered => new DeliveredState(),
        OrderStatus.NotDelivered => new NotDeliveredState(),
        OrderStatus.Delayed => new DelayedState(),
        _ => throw new InvalidOperationException($"Unknown status: {status}")
    };
}
