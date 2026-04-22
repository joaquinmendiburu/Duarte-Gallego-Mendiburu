namespace DarkKitchen.Domain.Entities;

public sealed class Session
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid Token { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
