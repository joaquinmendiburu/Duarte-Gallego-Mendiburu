namespace DarkKitchen.Domain.Enums;

/// <summary>
/// Defines the lifecycle actions of an order.
/// </summary>
public enum OrderAction
{
    /// <summary>
    /// Mark the order as prepared and ready for dispatch.
    /// </summary>
    Prepare,

    /// <summary>
    /// Cancel the order. Only allowed by Admin.
    /// </summary>
    Cancel,

    /// <summary>
    /// Dispatch the order for delivery.
    /// </summary>
    Dispatch,

    /// <summary>
    /// Mark the order as successfully delivered.
    /// </summary>
    Deliver,

    /// <summary>
    /// Mark the order as not delivered (failed delivery attempt).
    /// </summary>
    NotDeliver,

    /// <summary>
    /// Delay the order for later preparation.
    /// </summary>
    Delay
}
