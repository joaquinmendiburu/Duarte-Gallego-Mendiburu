using AutoMapper;
using DarkKitchen.Application.DTOs.Client.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Automappers;

public class ClientProfile : Profile
{
    public ClientProfile()
    {
        CreateMap<Client, ClientResponse>();
    }
}
