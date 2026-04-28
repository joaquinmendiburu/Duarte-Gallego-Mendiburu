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
                "El campo dateTo debe ser mayor o igual a dateFrom");
        }
    }
}
