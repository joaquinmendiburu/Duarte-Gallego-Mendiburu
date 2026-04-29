namespace DarkKitchen.Application.DTOs.Report.Response;

public record SalesReportResponse
{
    public IList<SalesReportPeriodResponse> Periods { get; init; } = [];
    public decimal GrandTotal { get; init; }
}
