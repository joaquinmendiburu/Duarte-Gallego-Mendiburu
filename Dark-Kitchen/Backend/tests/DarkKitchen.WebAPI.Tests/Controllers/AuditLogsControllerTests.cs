using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.DTOs.AuditLog.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class AuditLogsControllerTests
{
    private Mock<IAuditLogService> _auditLogServiceMock = null!;
    private AuditLogsController _controller = null!;
    private GetAuditLogsRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _auditLogServiceMock = new Mock<IAuditLogService>();
        _controller = new AuditLogsController(_auditLogServiceMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        _validRequest = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = Guid.NewGuid(),
            DateFrom = "2026-04-23T08:00:00Z",
            DateTo = "2026-04-23T10:00:00Z",
        };
    }

    [TestMethod]
    public async Task Get_WhenValidRequest_ShouldReturnOk()
    {
        var expectedResponse = new List<AuditLogResponse>
        {
            new()
            {
                Id = Guid.NewGuid(),
                EntityName = "Product",
                EntityId = _validRequest.EntityId!.Value,
                Action = "Create",
                Description = "Product created. Code: 'BURG001', Name: 'Combo Burger XL'.",
                UserId = Guid.NewGuid(),
                UserEmail = "admin@darkkitchen.com",
                Timestamp = new DateTime(2026, 4, 23, 9, 0, 0, DateTimeKind.Utc),
            },
        };

        _auditLogServiceMock
            .Setup(s => s.GetAuditLogs(It.IsAny<GetAuditLogsRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.GetAuditLogs(_validRequest);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Get_ShouldForwardRequestAsIsToService()
    {
        _auditLogServiceMock
            .Setup(s => s.GetAuditLogs(It.IsAny<GetAuditLogsRequest>()))
            .ReturnsAsync([]);

        await _controller.GetAuditLogs(_validRequest);

        _auditLogServiceMock.Verify(
            s => s.GetAuditLogs(It.Is<GetAuditLogsRequest>(r =>
                r.EntityName == _validRequest.EntityName
                && r.EntityId == _validRequest.EntityId
                && r.DateFrom == _validRequest.DateFrom
                && r.DateTo == _validRequest.DateTo)),
            Times.Once);
    }

    [TestMethod]
    public async Task Get_WhenServiceThrowsValidationException_ShouldPropagate()
    {
        _auditLogServiceMock
            .Setup(s => s.GetAuditLogs(It.IsAny<GetAuditLogsRequest>()))
            .ThrowsAsync(new ValidationException("entityName", "entityName is required"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _controller.GetAuditLogs(new GetAuditLogsRequest()));
    }

    [TestMethod]
    public async Task Get_WhenServiceReturnsEmptyList_ShouldReturnOkWithEmptyList()
    {
        _auditLogServiceMock
            .Setup(s => s.GetAuditLogs(It.IsAny<GetAuditLogsRequest>()))
            .ReturnsAsync([]);

        var result = await _controller.GetAuditLogs(_validRequest);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        var value = (List<AuditLogResponse>)ok.Value!;
        Assert.AreEqual(0, value.Count);
    }
}
