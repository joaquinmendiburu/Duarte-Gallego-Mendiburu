namespace DarkKitchen.Domain.Entities;

public sealed class OrderItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal? AppliedDiscountPercentage { get; set; }
    public string? AppliedPromotionName { get; set; }
    public decimal LineTotal { get; set; }
}
