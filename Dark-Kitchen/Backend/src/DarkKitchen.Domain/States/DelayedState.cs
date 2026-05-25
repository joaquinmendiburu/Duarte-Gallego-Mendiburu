using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Domain.States;

public sealed class DelayedState : OrderState
{
  public override OrderStatus TransitionTo(OrderAction action, OrderStatus current)
  {
    return action switch
        {
            OrderAction.Prepare => OrderStatus.Prepared,
            _ => throw new InvalidStateTransitionException(action, current)
        };
  }
}
