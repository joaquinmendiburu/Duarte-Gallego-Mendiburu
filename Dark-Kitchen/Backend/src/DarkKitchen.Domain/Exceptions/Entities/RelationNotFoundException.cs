namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class RelationNotFoundException(string message) : Exception(message)
{
}
