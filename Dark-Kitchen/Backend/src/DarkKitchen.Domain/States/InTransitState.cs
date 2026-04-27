using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class InTransitState : OrderState
{
    public override OrderStatus TransitionTo(OrderStatus target, OrderStatus current)
    {
        return target is OrderStatus.Delivered or OrderStatus.NotDelivered
            ? target
            : throw new InvalidStateTransitionException(target, current);
    }
}
