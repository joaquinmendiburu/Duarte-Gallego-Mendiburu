using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IPromotionService
{
    Task<PromotionResponse> CreatePromotion(CreatePromotionRequest request);
    Task<PromotionResponse> UpdatePromotion(Guid id, UpdatePromotionRequest request);
    Task<List<PromotionResponse>> GetPromotions(GetPromotionsRequest request, bool isAdmin);
    Task<PromotionWithProductsResponse> AssociateProduct(Guid promotionId, AssociateProductRequest request);
    Task DisassociateProduct(Guid promotionId, Guid productId);
}
