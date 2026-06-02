using System.Globalization;
using AutoMapper;
using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.DTOs.AuditLog.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.AuditLogs;

public sealed class AuditLogService(
    IRepository<AuditLog> auditLogRepository,
    IMapper mapper,
    IAuditLogValidator validator) : IAuditLogService
{
    private readonly IRepository<AuditLog> _auditLogRepository = auditLogRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IAuditLogValidator _validator = validator;

    public void Log(AuditedEntity entity, Guid entityId, AuditAction action, string description, User user)
    {
        var log = new AuditLog
        {
            EntityName = entity,
            EntityId = entityId,
            Action = action,
            Description = description,
            UserId = user.Id,
            UserEmail = user.Email,
        };
        _auditLogRepository.Add(log);
    }

    public Task<List<AuditLogResponse>> GetAuditLogs(GetAuditLogsRequest request)
    {
        _validator.ValidateForGet(request);

        var entity = Enum.Parse<AuditedEntity>(request.EntityName!, ignoreCase: true);
        var entityId = request.EntityId!.Value;
        var dateFrom = ParseUtc(request.DateFrom!);
        var dateTo = ParseUtc(request.DateTo!);

        var logs = _auditLogRepository.GetAll(l =>
            l.EntityName == entity
            && l.EntityId == entityId
            && l.Timestamp >= dateFrom
            && l.Timestamp <= dateTo);

        var ordered = logs
            .OrderByDescending(l => l.Timestamp)
            .ToList();

        return Task.FromResult(ordered.Select(_mapper.Map<AuditLogResponse>).ToList());
    }

    private static DateTime ParseUtc(string value)
    {
        return DateTime.Parse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
    }
}
