using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class PreparedState : OrderState
{
    public override OrderStatus TransitionTo(OrderStatus target, OrderStatus current)
    {
        return target == OrderStatus.InTransit
            ? target
            : throw new InvalidStateTransitionException(target, current);
    }
}
