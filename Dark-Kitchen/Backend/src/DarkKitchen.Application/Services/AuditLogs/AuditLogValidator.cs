using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.AuditLogs;

public sealed class AuditLogValidator : ValidatorBase, IAuditLogValidator
{
    public void ValidateForGet(GetAuditLogsRequest request)
    {
        ValidateNullOrEmpty(request.EntityName, "entityName");

        if(!Enum.TryParse<AuditedEntity>(request.EntityName, ignoreCase: true, out _))
        {
            throw new ValidationException(
                "entityName",
                $"entityName must be one of: {string.Join(", ", Enum.GetNames<AuditedEntity>())}");
        }

        if(request.EntityId is null || request.EntityId == Guid.Empty)
        {
            throw new ValidationException("entityId", "entityId is required");
        }

        ValidateNullOrEmpty(request.DateFrom, "dateFrom");
        ValidateNullOrEmpty(request.DateTo, "dateTo");

        var dateFrom = ValidateIso8601DateTime(request.DateFrom!, "dateFrom");
        var dateTo = ValidateIso8601DateTime(request.DateTo!, "dateTo");

        if(dateTo <= dateFrom)
        {
            throw new ValidationException(
                "dateTo",
                "dateTo must be greater than dateFrom");
        }
    }
}
