namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class EntityNotFoundException(string entityName, string id)
    : Exception($"{entityName} with id {id} was not found")
{
}
