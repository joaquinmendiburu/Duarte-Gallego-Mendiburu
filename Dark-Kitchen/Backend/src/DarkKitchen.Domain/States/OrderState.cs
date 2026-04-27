using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Domain.States;

public abstract class OrderState
{
    public abstract OrderStatus TransitionTo(OrderStatus target, OrderStatus current);
}
