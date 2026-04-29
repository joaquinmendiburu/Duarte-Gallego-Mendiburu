using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Reports;

public sealed class ReportValidator : ValidatorBase, IReportValidator
{
    public void ValidateForTopProducts(TopProductsReportRequest request)
    {
        ValidateNullOrEmpty(request.DateFrom, "dateFrom");
        ValidateNullOrEmpty(request.DateTo, "dateTo");

        var parsedFrom = ValidateDateFormat(request.DateFrom!, "dateFrom");
        var parsedTo = ValidateDateFormat(request.DateTo!, "dateTo");

        if(parsedTo < parsedFrom)
        {
            throw new ValidationException(
                "dateTo",
                "DateTo must be greater than or equal to dateFrom");
        }
    }

    public void ValidateForSales(SalesReportRequest request)
    {
        var fromEmpty = string.IsNullOrWhiteSpace(request.DateFrom);
        var toEmpty = string.IsNullOrWhiteSpace(request.DateTo);
        if(fromEmpty && toEmpty)
        {
            return;
        }

        if(fromEmpty)
        {
            throw new ValidationException("dateFrom", $"DateFrom is required");
        }

        if(toEmpty)
        {
            throw new ValidationException("dateTo", $"DateTo is required");
        }

        var parsedFrom = ValidateDateFormat(request.DateFrom!, "dateFrom");
        var parsedTo = ValidateDateFormat(request.DateTo!, "dateTo");

        if(parsedTo < parsedFrom)
        {
            throw new ValidationException(
                "dateTo",
                "DateTo must be greater than or equal to dateFrom");
        }
    }
}
