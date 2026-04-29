namespace DarkKitchen.Domain.Exceptions;

public sealed class InvalidRequestException(string message) : Exception(message)
{
}
