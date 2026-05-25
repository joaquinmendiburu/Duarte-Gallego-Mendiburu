using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class PendingState : OrderState
{
    public override OrderStatus TransitionTo(OrderAction action, OrderStatus current)
    {
        return action switch
        {
            OrderAction.Prepare => OrderStatus.Prepared,
            OrderAction.Cancel => OrderStatus.Cancelled,
            OrderAction.Delay => OrderStatus.Delayed,
            _ => throw new InvalidStateTransitionException(action, current)
        };
    }
}
