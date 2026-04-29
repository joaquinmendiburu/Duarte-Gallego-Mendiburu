namespace DarkKitchen.Domain.Exceptions;

public sealed class ForbiddenOperationException(string message) : Exception(message)
{
}
