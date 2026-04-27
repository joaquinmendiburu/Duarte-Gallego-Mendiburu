using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class PendingState : OrderState
{
    public override OrderStatus TransitionTo(OrderStatus target, OrderStatus current)
    {
        return target switch
        {
            OrderStatus.Prepared => target,
            OrderStatus.Cancelled => target,
            _ => throw new InvalidStateTransitionException(target, current)
        };
    }
}
