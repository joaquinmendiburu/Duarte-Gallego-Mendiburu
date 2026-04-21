using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Automappers;

[ExcludeFromCodeCoverage]
public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponse>()
            .ForMember(
                dest => dest.ImageUrls,
                opt => opt.MapFrom(src => src.Images
                    .OrderBy(i => i.Index)
                    .Select(i => $"/api/v1/products/{src.Id}/images/{i.Index}")
                    .ToList()));
    }
}
