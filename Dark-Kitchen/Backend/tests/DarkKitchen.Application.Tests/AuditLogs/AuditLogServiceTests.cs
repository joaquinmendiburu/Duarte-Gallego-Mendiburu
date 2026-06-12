using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.DTOs.AuditLog.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.AuditLogs;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.AuditLogs;

[TestClass]
public class AuditLogServiceTests
{
    private Mock<IRepository<AuditLog>> _auditLogRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IAuditLogValidator> _validatorMock = null!;
    private IAuditLogService _service = null!;
    private User _user = null!;

    [TestInitialize]
    public void Setup()
    {
        _auditLogRepositoryMock = new Mock<IRepository<AuditLog>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IAuditLogValidator>();
        _service = new AuditLogService(
            _auditLogRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object);

        _user = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@darkkitchen.com",
        };

        _auditLogRepositoryMock
            .Setup(r => r.Add(It.IsAny<AuditLog>()))
            .Returns((AuditLog l) => l);
    }

    [TestMethod]
    public void Log_WhenCalled_ShouldPersistAuditLogWithExpectedFields()
    {
        var entityId = Guid.NewGuid();
        var description = "Product created. Code: 'BURG001', Name: 'Combo Burger XL'.";

        _service.Log(AuditedEntity.Product, entityId, AuditAction.Create, description, _user);

        _auditLogRepositoryMock.Verify(r => r.Add(It.Is<AuditLog>(l =>
            l.EntityName == AuditedEntity.Product
            && l.EntityId == entityId
            && l.Action == AuditAction.Create
            && l.Description == description
            && l.UserId == _user.Id
            && l.UserEmail == _user.Email
            && l.Timestamp != default)), Times.Once);
    }

    [TestMethod]
    public void Log_WhenCalledMultipleTimes_ShouldPersistEach()
    {
        var promotionId = Guid.NewGuid();

        _service.Log(AuditedEntity.Promotion, promotionId, AuditAction.Create, "Promotion created.", _user);
        _service.Log(AuditedEntity.Promotion, promotionId, AuditAction.Update, "Promotion updated.", _user);

        _auditLogRepositoryMock.Verify(r => r.Add(It.Is<AuditLog>(l =>
            l.EntityName == AuditedEntity.Promotion
            && l.EntityId == promotionId
            && l.Action == AuditAction.Create
            && l.Description == "Promotion created."
            && l.UserId == _user.Id
            && l.UserEmail == _user.Email)), Times.Once);

        _auditLogRepositoryMock.Verify(r => r.Add(It.Is<AuditLog>(l =>
            l.EntityName == AuditedEntity.Promotion
            && l.EntityId == promotionId
            && l.Action == AuditAction.Update
            && l.Description == "Promotion updated."
            && l.UserId == _user.Id
            && l.UserEmail == _user.Email)), Times.Once);
    }

    [TestMethod]
    public async Task GetAuditLogs_WhenValidRequest_ShouldReturnMappedLogs()
    {
        var entityId = Guid.NewGuid();
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Action = AuditAction.Create,
            Description = "Product created.",
            UserId = _user.Id,
            UserEmail = _user.Email,
            Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
        };
        var request = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = entityId,
            DateFrom = "2026-04-23T00:00:00Z",
            DateTo = "2026-04-23T23:59:00Z",
        };

        _auditLogRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()))
            .Returns([log]);

        _mapperMock
            .Setup(m => m.Map<AuditLogResponse>(log))
            .Returns(new AuditLogResponse { Id = log.Id, EntityId = log.EntityId });

        var response = await _service.GetAuditLogs(request);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual(log.Id, response[0].Id);
    }

    [TestMethod]
    public async Task GetAuditLogs_WhenInvalidRequest_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForGet(It.IsAny<GetAuditLogsRequest>()))
            .Throws(new ValidationException("entityName", "entityName is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetAuditLogs(new GetAuditLogsRequest()));

        _auditLogRepositoryMock.Verify(
            r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()),
            Times.Never);
    }

    [TestMethod]
    public async Task GetAuditLogs_ShouldFilterByEntityAndIdAndDateRange()
    {
        var entityId = Guid.NewGuid();
        var otherEntityId = Guid.NewGuid();
        var inRange = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
        };
        var wrongEntity = new AuditLog
        {
            EntityName = AuditedEntity.Promotion,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
        };
        var wrongId = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = otherEntityId,
            Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
        };
        var outOfRangeBefore = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 7, 0, 0, DateTimeKind.Utc),
        };
        var outOfRangeAfter = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 11, 0, 0, DateTimeKind.Utc),
        };
        var logs = new List<AuditLog> { inRange, wrongEntity, wrongId, outOfRangeBefore, outOfRangeAfter };
        var request = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = entityId,
            DateFrom = "2026-04-23T08:00:00Z",
            DateTo = "2026-04-23T10:00:00Z",
        };

        _auditLogRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()))
            .Returns((Expression<Func<AuditLog, bool>> pred, Expression<Func<AuditLog, object>>[] _) =>
                logs.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<AuditLogResponse>(It.IsAny<AuditLog>()))
            .Returns((AuditLog l) => new AuditLogResponse { Id = l.Id, EntityId = l.EntityId });

        var response = await _service.GetAuditLogs(request);

        Assert.AreEqual(1, response.Count);
    }

    [TestMethod]
    public async Task GetAuditLogs_ShouldIncludeBoundaryTimestamps()
    {
        var entityId = Guid.NewGuid();
        var atFrom = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 8, 0, 0, DateTimeKind.Utc),
        };
        var atTo = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 10, 0, 0, DateTimeKind.Utc),
        };
        var logs = new List<AuditLog> { atFrom, atTo };
        var request = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = entityId,
            DateFrom = "2026-04-23T08:00:00Z",
            DateTo = "2026-04-23T10:00:00Z",
        };

        _auditLogRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()))
            .Returns((Expression<Func<AuditLog, bool>> pred, Expression<Func<AuditLog, object>>[] _) =>
                logs.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<AuditLogResponse>(It.IsAny<AuditLog>()))
            .Returns((AuditLog l) => new AuditLogResponse { Id = l.Id });

        var response = await _service.GetAuditLogs(request);

        Assert.AreEqual(2, response.Count);
    }

    [TestMethod]
    public async Task GetAuditLogs_ShouldOrderByTimestampDescending()
    {
        var entityId = Guid.NewGuid();
        var older = new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 8, 0, 0, DateTimeKind.Utc),
        };
        var newer = new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 9, 30, 0, DateTimeKind.Utc),
        };
        var request = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = entityId,
            DateFrom = "2026-04-23T00:00:00Z",
            DateTo = "2026-04-23T23:59:00Z",
        };

        _auditLogRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()))
            .Returns([older, newer]);

        _mapperMock
            .Setup(m => m.Map<AuditLogResponse>(It.IsAny<AuditLog>()))
            .Returns((AuditLog l) => new AuditLogResponse { Id = l.Id, Timestamp = l.Timestamp });

        var response = await _service.GetAuditLogs(request);

        Assert.AreEqual(newer.Id, response[0].Id);
        Assert.AreEqual(older.Id, response[1].Id);
    }

    [TestMethod]
    public async Task GetAuditLogs_WhenNoMatch_ShouldReturnEmptyList()
    {
        var request = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = Guid.NewGuid(),
            DateFrom = "2026-04-23T00:00:00Z",
            DateTo = "2026-04-23T23:59:00Z",
        };

        _auditLogRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()))
            .Returns([]);

        var response = await _service.GetAuditLogs(request);

        Assert.AreEqual(0, response.Count);
    }

    [TestMethod]
    public void AuditLogResponse_WithCopyConstructor_ShouldClone()
    {
        var original = new AuditLogResponse
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            EntityName = "Product",
            EntityId = Guid.NewGuid(),
            Action = "Create",
            Description = "Some description",
            UserId = Guid.NewGuid(),
            UserEmail = "admin@darkkitchen.com",
        };

        var clone = original with { Description = "Updated description" };

        Assert.AreEqual(original.Id, clone.Id);
        Assert.AreEqual(original.EntityName, clone.EntityName);
        Assert.AreEqual("Updated description", clone.Description);
    }

    [TestMethod]
    public async Task GetAuditLogs_WhenPromotionEntityName_ShouldFilterByPromotion()
    {
        var entityId = Guid.NewGuid();
        var promotion = new AuditLog
        {
            EntityName = AuditedEntity.Promotion,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
        };
        var product = new AuditLog
        {
            EntityName = AuditedEntity.Product,
            EntityId = entityId,
            Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
        };
        var logs = new List<AuditLog> { promotion, product };
        var request = new GetAuditLogsRequest
        {
            EntityName = "Promotion",
            EntityId = entityId,
            DateFrom = "2026-04-23T08:00:00Z",
            DateTo = "2026-04-23T10:00:00Z",
        };

        _auditLogRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<AuditLog, bool>>>(),
                It.IsAny<Expression<Func<AuditLog, object>>[]>()))
            .Returns((Expression<Func<AuditLog, bool>> pred, Expression<Func<AuditLog, object>>[] _) =>
                logs.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<AuditLogResponse>(It.IsAny<AuditLog>()))
            .Returns((AuditLog l) => new AuditLogResponse { Id = l.Id, EntityName = l.EntityName.ToString() });

        var response = await _service.GetAuditLogs(request);

        Assert.AreEqual(1, response.Count);
        Assert.AreEqual("Promotion", response[0].EntityName);
    }
}
