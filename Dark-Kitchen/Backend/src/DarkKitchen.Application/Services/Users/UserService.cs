using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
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
        var users = _userRepository.GetAll(BuildUsersFilter(roles, firstName, lastName));
        return await Task.FromResult(_mapper.Map<List<UserResponse>>(users));
    }

    public Task<UserResponse> UpdateUser(Guid id, UpdateUserRequest request, Guid currentUserId)
    {
        if(id == currentUserId)
        {
            throw new SelfModificationException();
        }

        _validator.ValidateForUserUpdate(request);

        var user = _userRepository.Get(u => u.Id == id);

        if(user.IsDeleted)
        {
            throw new EntityNotFoundException($"User with Id '{id}' not found");
        }

        if(!string.IsNullOrEmpty(request.Email) &&
            _userRepository.Exist(u => u.Email == request.Email && u.Id != id))
        {
            throw new EntityAlreadyExistsException("User", $"Email '{request.Email}'");
        }

        if(!string.IsNullOrEmpty(request.FirstName))
        {
            user.FirstName = request.FirstName;
        }

        if(!string.IsNullOrEmpty(request.LastName))
        {
            user.LastName = request.LastName;
        }

        if(!string.IsNullOrEmpty(request.Email))
        {
            user.Email = request.Email;
        }

        if(!string.IsNullOrEmpty(request.CountryCode))
        {
            user.CountryCode = request.CountryCode;
        }

        if(!string.IsNullOrEmpty(request.Phone))
        {
            user.Phone = request.Phone;
        }

        if(!string.IsNullOrEmpty(request.Password))
        {
            user.Password = request.Password;
        }

        _userRepository.Update(user);
        return Task.FromResult(_mapper.Map<UserResponse>(user));
    }

    public Task DeleteUser(Guid id, Guid currentUserId)
    {
        if(id == currentUserId)
        {
            throw new SelfDeletionException();
        }

        var user = _userRepository.Get(u => u.Id == id);

        if(user.IsDeleted)
        {
            throw new EntityNotFoundException($"User with Id '{id}' not found");
        }

        user.IsDeleted = true;
        _userRepository.Update(user);
        return Task.CompletedTask;
    }

    private static Expression<Func<User, bool>> BuildUsersFilter(string[]? roles, string? firstName, string? lastName)
    {
        return u =>
        !u.IsDeleted &&
        (roles == null || roles.Length == 0 || roles.Contains(u.Role.ToString())) &&
        (string.IsNullOrWhiteSpace(firstName) || u.FirstName.ToUpper().Contains(firstName.ToUpper())) &&
        (string.IsNullOrWhiteSpace(lastName) || u.LastName.ToUpper().Contains(lastName.ToUpper()));
    }
}