namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class EntityAlreadyExistsException(string entityName, string attributeName)
    : Exception($"{entityName} with {attributeName} already exists")
{
}
