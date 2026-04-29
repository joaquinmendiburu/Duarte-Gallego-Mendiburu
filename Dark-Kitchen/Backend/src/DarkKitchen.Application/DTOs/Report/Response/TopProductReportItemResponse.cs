namespace DarkKitchen.Application.DTOs.Report.Response;

public record TopProductReportItemResponse
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int TotalQuantity { get; init; }
    public IList<string> ImageUrls { get; init; } = [];
}
