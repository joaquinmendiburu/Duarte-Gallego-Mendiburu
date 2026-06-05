namespace DarkKitchen.Domain.Entities;

public sealed class PromotionProduct
{
    private PromotionProduct()
    {
    }

    public PromotionProduct(Guid promotionId, Guid productId)
    {
        PromotionId = promotionId;
        ProductId = productId;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid PromotionId { get; private set; }
    public Guid ProductId { get; private set; }
    public Promotion Promotion { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
}
