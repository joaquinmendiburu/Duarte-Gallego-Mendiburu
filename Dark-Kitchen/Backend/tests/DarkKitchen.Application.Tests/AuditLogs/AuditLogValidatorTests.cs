using DarkKitchen.Application.DTOs.AuditLog.Request;
using DarkKitchen.Application.Services.AuditLogs;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.AuditLogs;

[TestClass]
public class AuditLogValidatorTests
{
    private AuditLogValidator _validator = null!;
    private GetAuditLogsRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new AuditLogValidator();
        _validRequest = new GetAuditLogsRequest
        {
            EntityName = "Product",
            EntityId = Guid.NewGuid(),
            DateFrom = "2026-04-23T08:00:00Z",
            DateTo = "2026-04-23T10:00:00Z",
        };
    }

    [TestMethod]
    public void Validate_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForGet(_validRequest);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsNull_ShouldThrowValidationException()
    {
        var request = _validRequest with { EntityName = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("entityName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { EntityName = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("entityName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsWhitespace_ShouldThrowValidationException()
    {
        var request = _validRequest with { EntityName = "   " };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("entityName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsUnknown_ShouldThrowValidationException()
    {
        var request = _validRequest with { EntityName = "Order" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("entityName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsPromotion_ShouldNotThrow()
    {
        var request = _validRequest with { EntityName = "Promotion" };

        _validator.ValidateForGet(request);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsUppercase_ShouldNotThrow()
    {
        var request = _validRequest with { EntityName = "PRODUCT" };

        _validator.ValidateForGet(request);
    }

    [TestMethod]
    public void Validate_WhenEntityNameIsLowercase_ShouldNotThrow()
    {
        var request = _validRequest with { EntityName = "promotion" };

        _validator.ValidateForGet(request);
    }

    [TestMethod]
    public void Validate_WhenEntityIdIsNull_ShouldThrowValidationException()
    {
        var request = _validRequest with { EntityId = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("entityId", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEntityIdIsEmptyGuid_ShouldThrowValidationException()
    {
        var request = _validRequest with { EntityId = Guid.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("entityId", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateFromIsNull_ShouldThrowValidationException()
    {
        var request = _validRequest with { DateFrom = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateFromIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { DateFrom = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateToIsNull_ShouldThrowValidationException()
    {
        var request = _validRequest with { DateTo = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateToIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { DateTo = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateFromIsInvalidFormat_ShouldThrowValidationException()
    {
        var request = _validRequest with { DateFrom = "not-a-date" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateToIsInvalidFormat_ShouldThrowValidationException()
    {
        var request = _validRequest with { DateTo = "not-a-date" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateFromGreaterThanDateTo_ShouldThrowValidationException()
    {
        var request = _validRequest with
        {
            DateFrom = "2026-04-23T10:00:00Z",
            DateTo = "2026-04-23T08:00:00Z",
        };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateFromEqualsDateTo_ShouldThrowValidationException()
    {
        var request = _validRequest with
        {
            DateFrom = "2026-04-23T08:00:00Z",
            DateTo = "2026-04-23T08:00:00Z",
        };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForGet(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDateAcceptsNonUtcIso8601_ShouldNotThrow()
    {
        var request = _validRequest with
        {
            DateFrom = "2026-04-23T08:00:00",
            DateTo = "2026-04-23T10:00:00",
        };

        _validator.ValidateForGet(request);
    }
}
