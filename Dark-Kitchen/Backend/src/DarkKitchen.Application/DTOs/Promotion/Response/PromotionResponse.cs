namespace DarkKitchen.Application.DTOs.Promotion.Response;

public record PromotionResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateOnly ValidFrom { get; init; }
    public DateOnly ValidTo { get; init; }
    public decimal DiscountPercentage { get; init; }
}
