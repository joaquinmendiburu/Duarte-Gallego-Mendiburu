namespace DarkKitchen.Domain.Exceptions.Entities;

public sealed class EntityAlreadyAssociatedException(string entityCode)
    : Exception($"El producto {entityCode} ya está asociado a esta promoción")
{
}
