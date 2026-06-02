using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.DTOs.AuditLog.Response;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IAuditLogService
{
    void Log(AuditedEntity entity, Guid entityId, AuditAction action, string description, User user);
    Task<List<AuditLogResponse>> GetAuditLogs(GetAuditLogsRequest request);
}
