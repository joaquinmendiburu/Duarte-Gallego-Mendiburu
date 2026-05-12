using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DarkKitchen.Application.DTOs.DeliveryType.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Automappers;

[ExcludeFromCodeCoverage]
public class DeliveryTypeProfile : Profile
{
    public DeliveryTypeProfile()
    {
        CreateMap<DeliveryType, DeliveryTypeResponse>();
    }
}
