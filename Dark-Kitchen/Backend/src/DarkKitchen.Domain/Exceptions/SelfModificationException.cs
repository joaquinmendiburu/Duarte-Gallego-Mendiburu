namespace DarkKitchen.Domain.Exceptions;

public sealed class SelfModificationException() : Exception("You cannot modify your own account")
{
}
