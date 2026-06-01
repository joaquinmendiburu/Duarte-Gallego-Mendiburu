using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class NotDeliveredState : OrderState
{
    public override OrderStatus TransitionTo(OrderAction action, OrderStatus current)
    {
        throw new InvalidStateTransitionException(action, current);
    }
}
