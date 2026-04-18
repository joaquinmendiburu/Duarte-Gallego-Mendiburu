using AutoMapper;
using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Users;

public class UserService(
    IRepository<User> clientRepository,
    IMapper mapper,
    IUserValidator validator) : IUserService
{
    private readonly IRepository<User> _clientRepository = clientRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IUserValidator _validator = validator;

    public async Task<UserResponse> CreateClient(CreateUserRequest request)
    {
        _validator.ValidateForCreation(request);

        if(_clientRepository.Exist(c => c.Email == request.Email))
        {
            throw new EntityAlreadyExistsException("User", $"Email '{request.Email}'");
        }

        var client = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            CountryCode = request.CountryCode,
            Phone = request.Phone,
            Password = request.Password,
            Role = Roles.Client
        };

        var addedClient = _clientRepository.Add(client);

        return await Task.FromResult(_mapper.Map<UserResponse>(addedClient));
    }

    public Task<UserResponse> CreateInternalUser(CreateUserRequest request)
    {
        throw new NotImplementedException();
    }
}
