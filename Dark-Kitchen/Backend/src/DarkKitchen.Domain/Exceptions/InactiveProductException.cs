namespace DarkKitchen.Domain.Exceptions;

public sealed class InactiveProductException(string code)
    : Exception($"Product {code} is inactive")
{
}
