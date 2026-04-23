namespace DarkKitchen.Application.DTOs.Promotion.Request;

public record GetPromotionsRequest
{
    public string? Date { get; init; }
    public bool IncludeAll { get; init; }
}
