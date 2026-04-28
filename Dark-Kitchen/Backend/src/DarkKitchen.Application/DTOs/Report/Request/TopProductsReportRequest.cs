namespace DarkKitchen.Application.DTOs.Report.Request;

public record TopProductsReportRequest
{
    public string? DateFrom { get; init; }
    public string? DateTo { get; init; }
}
