using DarkKitchen.Application.DTOs.Product.Response;

namespace DarkKitchen.Application.DTOs.Promotion.Response;

public record PromotionWithProductsResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateOnly ValidFrom { get; init; }
    public DateOnly ValidTo { get; init; }
    public decimal DiscountPercentage { get; init; }
    public IList<ProductSummaryResponse> Products { get; init; } = [];
}
