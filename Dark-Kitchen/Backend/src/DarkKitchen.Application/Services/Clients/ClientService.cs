using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.DTOs.Client.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Clients;

public class ClientService(IRepository<Client> clientRepository) : IClientService
{
    private readonly IRepository<Client> _clientRepository = clientRepository;

    public async Task<ClientResponse> CreateClient(CreateClientRequest request)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            CountryCode = request.CountryCode,
            Phone = request.Phone,
            PasswordHash = request.Password,
            Role = "Client"
        };

        _clientRepository.Add(client);

        return await Task.FromResult(MapToResponse(client));
    }

    private static ClientResponse MapToResponse(Client client) => new()
    {
        FirstName = client.FirstName,
        LastName = client.LastName,
        Email = client.Email,
        CountryCode = client.CountryCode,
        Phone = client.Phone,
        Role = client.Role
    };
}