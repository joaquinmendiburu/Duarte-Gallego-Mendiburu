namespace DarkKitchen.Application.DTOs.Promotion.Request;

public sealed record UpdatePromotionRequest
{
    public string Name { get; init; } = string.Empty;
    public string ValidFrom { get; init; } = string.Empty;
    public string ValidTo { get; init; } = string.Empty;
    public decimal DiscountPercentage { get; init; }
}
