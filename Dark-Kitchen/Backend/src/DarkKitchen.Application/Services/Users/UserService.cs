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
    IRepository<User> userRepository,
    IMapper mapper,
    IUserValidator validator) : IUserService
{
    private readonly IRepository<User> _userRepository = userRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IUserValidator _validator = validator;

    public async Task<UserResponse> CreateClient(CreateUserRequest request)
    {
        _validator.ValidateForClientCreation(request);

        if(_userRepository.Exist(c => c.Email == request.Email))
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

        var addedClient = _userRepository.Add(client);

        return await Task.FromResult(_mapper.Map<UserResponse>(addedClient));
    }

    public async Task<UserResponse> CreateInternalUser(CreateUserRequest request)
    {
        _validator.ValidateForInternalUserCreation(request);

        if(_userRepository.Exist(c => c.Email == request.Email))
        {
            throw new EntityAlreadyExistsException("User", $"Email '{request.Email}'");
        }

        var role = Enum.Parse<Roles>(request.Role, ignoreCase: true);

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            CountryCode = request.CountryCode,
            Phone = request.Phone,
            Password = request.Password,
            Role = role,
        };

        var addedUser = _userRepository.Add(user);

        return await Task.FromResult(_mapper.Map<UserResponse>(addedUser));
    }

    public async Task<List<UserResponse>> GetAllUsers(string[]? roles = null, string? firstName = null, string? lastName = null)
    {
        var users = _userRepository.GetAll().Where(u => !u.IsDeleted).ToList();
        if(roles is { Length: > 0 })
        {
            users = users.Where(u => roles.Contains(u.Role.ToString())).ToList();
        }

        if(!string.IsNullOrEmpty(firstName))
        {
            users = users.Where(u => u.FirstName.Contains(firstName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if(!string.IsNullOrEmpty(lastName))
        {
            users = users.Where(u => u.LastName.Contains(lastName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return await Task.FromResult(_mapper.Map<List<UserResponse>>(users));
    }
}
