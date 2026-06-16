namespace DarkKitchen.Domain.Enums;

/// <summary>
/// Defines the lifecycle status of an order.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Order created but not yet processed.
    /// </summary>
    Pending,

    /// <summary>
    /// Order prepared and ready for dispatch.
    /// </summary>
    Prepared,

    /// <summary>
    /// Order cancelled.
    /// </summary>
    Cancelled,

    /// <summary>
    /// Order is on the way to the customer.
    /// </summary>
    InTransit,

    /// <summary>
    /// Order successfully delivered.
    /// </summary>
    Delivered,

    /// <summary>
    /// Delivery attempt failed.
    /// </summary>
    NotDelivered,

    /// <summary>
    /// Order delayed.
    /// </summary>
    Delayed
}
