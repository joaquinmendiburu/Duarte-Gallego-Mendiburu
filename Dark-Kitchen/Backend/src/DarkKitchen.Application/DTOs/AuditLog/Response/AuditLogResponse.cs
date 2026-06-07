namespace DarkKitchen.Application.DTOs.AuditLog.Response;

public record AuditLogResponse
{
    public Guid Id { get; init; }
    public DateTime Timestamp { get; init; }
    public string EntityName { get; init; } = string.Empty;
    public Guid EntityId { get; init; }
    public string Action { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid UserId { get; init; }
    public string UserEmail { get; init; } = string.Empty;
}
