using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class NotDeliveredState : OrderState
{
    public override OrderStatus TransitionTo(OrderStatus target, OrderStatus current)
    {
        throw new InvalidStateTransitionException(target, current);
    }
}
