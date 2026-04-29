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

    [TestMethod]
    public void ValidateForSales_WhenBothDatesOmitted_ShouldNotThrow()
    {
        var request = new SalesReportRequest();
        _validator.ValidateForSales(request);
    }

    [TestMethod]
    public void ValidateForSales_WhenBothDatesWhitespace_ShouldNotThrow()
    {
        var request = new SalesReportRequest { DateFrom = "   ", DateTo = " " };
        _validator.ValidateForSales(request);
    }

    [TestMethod]
    public void ValidateForSales_WhenOnlyDateFromProvided_ShouldThrowValidationException()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = null };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForSales(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void ValidateForSales_WhenOnlyDateToProvided_ShouldThrowValidationException()
    {
        var request = new SalesReportRequest { DateFrom = string.Empty, DateTo = "2026-01-31" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForSales(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void ValidateForSales_WhenDateFromInvalidFormat_ShouldThrowValidationException()
    {
        var request = new SalesReportRequest { DateFrom = "31-01-2026", DateTo = "2026-01-31" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForSales(request));

        Assert.AreEqual("dateFrom", ex.Field);
    }

    [TestMethod]
    public void ValidateForSales_WhenDateToInvalidFormat_ShouldThrowValidationException()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "not-a-date" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForSales(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void ValidateForSales_WhenDateToBeforeDateFrom_ShouldThrowValidationException()
    {
        var request = new SalesReportRequest { DateFrom = "2026-03-31", DateTo = "2026-01-01" };

        var ex = Assert.ThrowsException<ValidationException>(() =>
            _validator.ValidateForSales(request));

        Assert.AreEqual("dateTo", ex.Field);
    }

    [TestMethod]
    public void ValidateForSales_WhenDateToEqualsDateFrom_ShouldNotThrow()
    {
        var request = new SalesReportRequest { DateFrom = "2026-06-01", DateTo = "2026-06-01" };
        _validator.ValidateForSales(request);
    }

    [TestMethod]
    public void ValidateForSales_WhenBothDatesValid_ShouldNotThrow()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "2026-12-31" };
        _validator.ValidateForSales(request);
    }
}
