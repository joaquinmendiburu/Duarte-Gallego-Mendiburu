using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Domain.Entities;

public sealed class AuditLog
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public AuditedEntity EntityName { get; set; }
    public Guid EntityId { get; set; }
    public AuditAction Action { get; set; }
    public string Description { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
}
