using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.DTOs.PromotionProduct.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Automappers;

[ExcludeFromCodeCoverage]
public class PromotionProfile : Profile
{
    public PromotionProfile()
    {
        CreateMap<Product, ProductSummaryResponse>();
        CreateMap<Promotion, PromotionResponse>();
        CreateMap<Promotion, PromotionWithProductsResponse>();
        CreateMap<PromotionProduct, PromotionProductResponse>();
    }
}
