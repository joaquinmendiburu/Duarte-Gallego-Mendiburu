using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.Services.Reports;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.Reports;

[TestClass]
public class ReportValidatorTests
{
    private ReportValidator _validator = null!;
    private TopProductsReportRequest _validTopProductsRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new ReportValidator();
        _validTopProductsRequest = new TopProductsReportRequest
        {
            DateFrom = "2026-01-01",
            DateTo = "2026-03-31",
        };
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForTopProducts(_validTopProductsRequest);
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenDateFromIsNull_ShouldThrowValidationException()
    {
        var request = _validTopProductsRequest with { DateFrom = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForTopProducts(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenDateToIsNull_ShouldThrowValidationException()
    {
        var request = _validTopProductsRequest with { DateTo = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForTopProducts(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenDateFromInvalidFormat_ShouldThrowValidationException()
    {
        var request = _validTopProductsRequest with { DateFrom = "not-a-date" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForTopProducts(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenDateToInvalidFormat_ShouldThrowValidationException()
    {
        var request = _validTopProductsRequest with { DateTo = "31-03-2026" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForTopProducts(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenDateToBeforeDateFrom_ShouldThrowValidationException()
    {
        var request = _validTopProductsRequest with
        {
            DateFrom = "2026-03-31",
            DateTo = "2026-01-01",
        };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForTopProducts(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void ValidateForTopProducts_WhenDateToEqualsDateFrom_ShouldNotThrow()
    {
        var request = _validTopProductsRequest with
        {
            DateFrom = "2026-03-15",
            DateTo = "2026-03-15",
        };

        _validator.ValidateForTopProducts(request);
    }
}
