namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class EntityAlreadyAssociatedException(string entityCode)
    : Exception($"Entity with code {entityCode} is already associated")
{
}
