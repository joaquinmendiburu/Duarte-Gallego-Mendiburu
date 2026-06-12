using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.DTOs.Session.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Sessions;

public sealed class SessionService(
    IRepository<Session> sessionRepository,
    IRepository<User> userRepository) : ISessionService
{
    private readonly IRepository<Session> _sessionRepository = sessionRepository;
    private readonly IRepository<User> _userRepository = userRepository;

    private static readonly Dictionary<Roles, List<string>> _rolePermissions = new()
    {
        [Roles.Admin] = [
        Permission.CreateUser,
        Permission.GetUsers,
        Permission.EditUser,
        Permission.DeleteUser,
        Permission.CreateProduct,
        Permission.EditProduct,
        Permission.GetProducts,
        Permission.GetProductImage,
        Permission.CreatePromotion,
        Permission.EditPromotion,
        Permission.GetPromotions,
        Permission.AssociateProductToPromotion,
        Permission.DisassociateProductFromPromotion,
        Permission.Logout,
        Permission.CreateOrder,
        Permission.UpdateOrderState,
        Permission.GetOrders,
        Permission.GetReports,
        Permission.GetDeliveryTypes,
        Permission.CreateDeliveryType,
        Permission.EditDeliveryType,
        Permission.GetImporters,
        Permission.ImportProducts,
        Permission.GetAuditLogs,
    ],
        [Roles.Dispatcher] = [
        Permission.Logout,
        Permission.UpdateOrderState,
        Permission.GetOrders,
    ],
        [Roles.Client] = [
        Permission.GetProducts,
        Permission.GetProductImage,
        Permission.GetPromotions,
        Permission.Logout,
        Permission.CreateOrder,
        Permission.GetClientOrders,
        Permission.GetDeliveryTypes,
    ],
    };

    public User? GetUserByToken(Guid token)
    {
        var session = _sessionRepository.GetAll(s => s.Token == token).FirstOrDefault();
        if(session is null)
        {
            return null;
        }

        return _userRepository.GetAll(u => u.Id == session.UserId && !u.IsDeleted).FirstOrDefault();
    }

    public LoginResponse Login(LoginRequest request)
    {
        var user = _userRepository
            .GetAll(u => u.Email == request.Email && u.Password == request.Password && !u.IsDeleted)
            .FirstOrDefault();

        if(user is null)
        {
            throw new EntityNotFoundException("Invalid credentials");
        }

        var session = new Session { UserId = user.Id };
        _sessionRepository.Add(session);

        return new LoginResponse { Id = session.Id, Token = session.Token, Role = user.Role.ToString(), UserId = user.Id };
    }

    public LoginResponse GetSession(Guid sessionId, Guid token)
    {
        var session = _sessionRepository
            .GetAll(s => s.Id == sessionId && s.Token == token)
            .FirstOrDefault();

        if(session is null)
        {
            throw new EntityNotFoundException("Session not found");
        }

        var user = _userRepository
            .GetAll(u => u.Id == session.UserId && !u.IsDeleted)
            .FirstOrDefault();

        if(user is null)
        {
            throw new EntityNotFoundException("Session not found");
        }

        return new LoginResponse
        {
            Id = session.Id,
            Token = session.Token,
            Role = user.Role.ToString(),
            UserId = user.Id,
        };
    }

    public void Logout(Guid token)
    {
        var session = _sessionRepository.GetAll(s => s.Token == token).FirstOrDefault();

        if(session is null)
        {
            throw new EntityNotFoundException("Session not found");
        }

        _sessionRepository.Delete(session);
    }

    public bool HasPermission(Roles role, string permission) =>
        _rolePermissions.TryGetValue(role, out var permissions) && permissions.Contains(permission);
}
