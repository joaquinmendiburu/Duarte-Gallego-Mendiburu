namespace DarkKitchen.Application.DTOs.PromotionProduct.Response;

public record PromotionProductResponse
{
    public Guid Id { get; init; }
    public Guid PromotionId { get; init; }
    public Guid ProductId { get; init; }
}
