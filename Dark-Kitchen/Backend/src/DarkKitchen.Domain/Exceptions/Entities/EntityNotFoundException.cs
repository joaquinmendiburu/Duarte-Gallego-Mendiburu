namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class EntityNotFoundException(string message) : Exception(message)
{
}
