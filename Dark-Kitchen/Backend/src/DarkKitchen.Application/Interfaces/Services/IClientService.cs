using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.DTOs.Client.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IClientService
{
    Task<ClientResponse> CreateClientAsync(CreateClientRequest request);
}