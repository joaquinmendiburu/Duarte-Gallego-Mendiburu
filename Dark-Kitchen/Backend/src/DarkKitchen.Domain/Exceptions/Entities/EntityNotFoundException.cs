namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string message)
        : base(message)
    {
    }

    public EntityNotFoundException(string entityName, string id)
        : base($"{entityName} with id {id} was not found")
    {
    }
}
