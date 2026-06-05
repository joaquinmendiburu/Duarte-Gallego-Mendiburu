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
        CreateMap<PromotionProduct, ProductSummaryResponse>()
            .ForMember(dest => dest.AssociationId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Product.Id))
            .IncludeMembers(src => src.Product);
        CreateMap<Promotion, PromotionResponse>()
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.PromotionProducts));
        CreateMap<Promotion, PromotionWithProductsResponse>();
        CreateMap<PromotionProduct, PromotionProductResponse>();
    }
}
