using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class PreparedState : OrderState
{
    public override OrderStatus TransitionTo(OrderAction action, OrderStatus current)
    {
        return action == OrderAction.Dispatch
            ? OrderStatus.InTransit
            : throw new InvalidStateTransitionException(action, current);
    }
}
