using DarkKitchen.Application.DTOs.Promotion.Response;

namespace DarkKitchen.Application.DTOs.Order.Response;

public class OrderItemResponse
{
    public string ProductCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public AppliedPromotionResponse? AppliedPromotion { get; set; }
    public decimal LineTotal { get; set; }
}
