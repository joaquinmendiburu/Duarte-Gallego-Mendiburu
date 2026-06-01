using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class InTransitState : OrderState
{
    public override OrderStatus TransitionTo(OrderAction action, OrderStatus current)
    {
        return action is OrderAction.Deliver or OrderAction.NotDeliver
            ? action == OrderAction.Deliver ? OrderStatus.Delivered : OrderStatus.NotDelivered
            : throw new InvalidStateTransitionException(action, current);
    }
}
