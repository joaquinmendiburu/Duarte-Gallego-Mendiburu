using DarkKitchen.Application.DTOs.PromotionProduct.Request;
using DarkKitchen.Application.DTOs.PromotionProduct.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IPromotionProductService
{
    Task<PromotionProductResponse> AssociateAsync(CreatePromotionProductRequest request);
    Task DisassociateAsync(Guid id);
}
