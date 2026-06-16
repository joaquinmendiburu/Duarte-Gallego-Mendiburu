namespace DarkKitchen.Application.DTOs.PromotionProduct.Request;

public class CreatePromotionProductRequest
{
    public Guid PromotionId { get; set; }
    public Guid ProductId { get; set; }
}
