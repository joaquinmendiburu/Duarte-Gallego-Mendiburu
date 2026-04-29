namespace DarkKitchen.Application.DTOs.Report.Response;

public record SalesReportPeriodResponse
{
    public int Year { get; init; }
    public int Month { get; init; }
    public IList<SalesReportClientResponse> Clients { get; init; } = [];
    public decimal PeriodTotal { get; init; }
}
