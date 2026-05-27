using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Domain.Exceptions;

public sealed class InvalidStateTransitionException(OrderAction action, OrderStatus current)
    : Exception($"Invalid action '{action}' from state '{current}'")
{
}
