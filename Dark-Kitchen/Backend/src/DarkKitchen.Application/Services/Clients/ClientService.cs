using AutoMapper;
using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.DTOs.Client.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validarors;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Clients;

public class ClientService(
    IRepository<Client> clientRepository,
    IMapper mapper,
    IClientValidator validator) : IClientService
{
    private readonly IRepository<Client> _clientRepository = clientRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IClientValidator _validator = validator;

    public async Task<ClientResponse> CreateClient(CreateClientRequest request)
    {
        _validator.ValidateForCreation(request);

        if (_clientRepository.Exist(c => c.Email == request.Email))
        {
            throw new EntityAlreadyExistsException("Client", $"Email '{request.Email}'");
        }

        var client = new Client
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            CountryCode = request.CountryCode,
            Phone = request.Phone,
            PasswordHash = request.Password,
            Role = Roles.Client
        };

        _clientRepository.Add(client);

        return await Task.FromResult(_mapper.Map<ClientResponse>(client));
    }
}