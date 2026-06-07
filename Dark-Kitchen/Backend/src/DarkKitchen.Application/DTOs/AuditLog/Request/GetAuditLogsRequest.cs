namespace DarkKitchen.Application.DTOs.AuditLog.Request;

public record GetAuditLogsRequest
{
    public string? EntityName { get; init; }
    public Guid? EntityId { get; init; }
    public string? DateFrom { get; init; }
    public string? DateTo { get; init; }
}
