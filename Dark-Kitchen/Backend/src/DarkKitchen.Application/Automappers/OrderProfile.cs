using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Automappers;

[ExcludeFromCodeCoverage]
public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderResponse>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

        CreateMap<OrderItem, OrderItemResponse>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.ProductName))
            .ForMember(d => d.AppliedPromotion, o => o.MapFrom(s =>
                s.AppliedPromotionName == null
                    ? null
                    : new AppliedPromotionResponse
                    {
                        Name = s.AppliedPromotionName,
                        DiscountPercentage = s.AppliedDiscountPercentage!.Value
                    }));

        CreateMap<OrderAddress, AddressResponse>();

        CreateMap<Order, OrderStateResponse>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    }
}
