using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Domain.Exceptions;

public sealed class InvalidStateTransitionException(OrderStatus target, OrderStatus current)
    : Exception($"Invalid transition from {current} to {target}")
{
}
