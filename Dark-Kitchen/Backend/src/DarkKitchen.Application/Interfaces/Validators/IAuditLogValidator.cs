using DarkKitchen.Application.DTOs.AuditLog.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IAuditLogValidator
{
    void ValidateForGet(GetAuditLogsRequest request);
}
