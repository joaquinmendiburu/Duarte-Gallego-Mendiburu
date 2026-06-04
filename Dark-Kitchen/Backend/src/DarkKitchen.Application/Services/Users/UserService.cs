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
using DarkKitchen.Domain.ValueObjects;

namespace DarkKitchen.Application.Services.Users;

public class UserService(
    IRepository<User> userRepository,
    IRepository<Order> orderRepository,
    IMapper mapper,
    IUserValidator validator) : IUserService
{
    private readonly IRepository<User> _userRepository = userRepository;
    private readonly IRepository<Order> _orderRepository = orderRepository;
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

    public async Task<List<UserResponse>> GetAllUsers(GetUsersRequest request)
    {
        var users = _userRepository.GetAll(BuildUsersFilter(request));
        return await Task.FromResult(_mapper.Map<List<UserResponse>>(users));
    }

    public async Task<UserResponse> UpdateUser(Guid id, UpdateUserRequest request, Guid currentUserId)
    {
        if(id == currentUserId)
        {
            throw new SelfModificationException();
        }

        var user = _userRepository.Get(u => u.Id == id && !u.IsDeleted);

        _validator.ValidateForUserUpdate(request);

        if(!string.IsNullOrEmpty(request.Email) &&
            _userRepository.Exist(u => u.Email == request.Email && u.Id != id))
        {
            throw new EntityAlreadyExistsException("User", $"Email '{request.Email}'");
        }

        var update = new UserUpdate(
            request.FirstName, request.LastName, request.Email,
            request.CountryCode, request.Phone, request.Password);
        user.ApplyUpdates(update);

        _userRepository.Update(user);
        return await Task.FromResult(_mapper.Map<UserResponse>(user));
    }

    public async Task DeleteUser(Guid id, Guid currentUserId)
    {
        if(id == currentUserId)
        {
            throw new SelfDeletionException();
        }

        var user = _userRepository.Get(u => u.Id == id && !u.IsDeleted);

        user.IsDeleted = true;
        _userRepository.Update(user);
        await Task.CompletedTask;
    }

    public Task<IEnumerable<ClientOrderSummaryResponse>> GetClientOrders(Guid id, GetClientOrdersRequest request, Guid currentUserId)
    {
        if(id != currentUserId)
        {
            throw new ForbiddenOperationException($"You can only access your own orders");
        }

        if(request.DateFrom.HasValue && request.DateTo.HasValue && request.DateTo.Value < request.DateFrom.Value)
        {
            throw new ValidationException("dateTo", "dateTo must be greater than or equal to dateFrom");
        }

        OrderStatus? statusFilter = null;
        if(request.Status is not null)
        {
            if(!Enum.TryParse<OrderStatus>(request.Status, out var parsed))
            {
                throw new ValidationException("status", $"Invalid status: {request.Status}");
            }

            statusFilter = parsed;
        }

        var dateFrom = request.DateFrom?.ToDateTime(TimeOnly.MinValue);
        var dateTo = request.DateTo?.ToDateTime(TimeOnly.MaxValue);

        var orders = _orderRepository.GetAll(
            o => o.ClientId == id
                && (statusFilter == null || o.Status == statusFilter)
                && (dateFrom == null || o.CreatedAt >= dateFrom)
                && (dateTo == null || o.CreatedAt <= dateTo),
            o => o.Client,
            o => o.Items);

        return Task.FromResult(orders.Select(o =>
        {
            var response = _mapper.Map<ClientOrderSummaryResponse>(o);
            response.TotalProducts = o.Items.Sum(i => i.Quantity);
            return response;
        }));
    }

    private static Expression<Func<User, bool>> BuildUsersFilter(GetUsersRequest request)
    {
        var firstName = NormalizeFilter(request.FirstName);
        var lastName = NormalizeFilter(request.LastName);
        var roles = request.Roles ?? [];

        return u =>
            !u.IsDeleted &&
            (roles.Length == 0 || roles.Contains(u.Role.ToString())) &&
            (firstName == null || u.FirstName.ToUpper().Contains(firstName)) &&
            (lastName == null || u.LastName.ToUpper().Contains(lastName));
    }

    private static string? NormalizeFilter(string? input)
    {
        return string.IsNullOrWhiteSpace(input) ? null : input.Trim().ToUpper();
    }

    private static void ApplyUpdates(User user, UpdateUserRequest request)
    {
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
    }
}
