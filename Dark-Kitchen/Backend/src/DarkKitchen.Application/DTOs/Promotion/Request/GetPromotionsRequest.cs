namespace DarkKitchen.Application.DTOs.Promotion.Request;

public record GetPromotionsRequest
{
    public string? Date { get; init; }
    public string? ProductLine { get; init; }
    public string? ProductCode { get; init; }
    public bool IncludeAll { get; init; }
}
