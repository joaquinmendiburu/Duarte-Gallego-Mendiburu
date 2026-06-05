namespace DarkKitchen.Domain.Entities;

public sealed class Promotion
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public decimal DiscountPercentage { get; set; }
    public IList<Product> Products { get; set; } = [];
    public ICollection<PromotionProduct> PromotionProducts { get; set; } = [];
}
