namespace DarkKitchen.Application.DTOs.Report.Response;

public record SalesReportClientResponse
{
    public Guid ClientId { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
}
