namespace DarkKitchen.Application.DTOs.Report.Request;

public record SalesReportRequest
{
    public string? DateFrom { get; init; }
    public string? DateTo { get; init; }
}
