namespace DarkKitchen.Domain.Exceptions;

public sealed class SelfDeletionException() : Exception("You cannot delete your own account")
{
}
