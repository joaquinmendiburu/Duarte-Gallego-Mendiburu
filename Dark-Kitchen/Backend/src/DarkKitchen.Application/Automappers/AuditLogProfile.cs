using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DarkKitchen.Application.DTOs.AuditLog.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Automappers;

[ExcludeFromCodeCoverage]
public class AuditLogProfile : Profile
{
    public AuditLogProfile()
    {
        CreateMap<AuditLog, AuditLogResponse>()
            .ForMember(d => d.EntityName, opt => opt.MapFrom(src => src.EntityName.ToString()))
            .ForMember(d => d.Action, opt => opt.MapFrom(src => src.Action.ToString()));
    }
}
