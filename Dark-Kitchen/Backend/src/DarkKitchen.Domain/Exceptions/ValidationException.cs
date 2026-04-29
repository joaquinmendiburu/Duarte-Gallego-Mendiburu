namespace DarkKitchen.Domain.Exceptions;

public class ValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
