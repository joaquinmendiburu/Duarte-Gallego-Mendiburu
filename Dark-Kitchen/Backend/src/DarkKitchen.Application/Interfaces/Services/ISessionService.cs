using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.DTOs.Session.Response;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Application.Interfaces.Services;

public interface ISessionService
{
    User? GetUserByToken(Guid token);
    LoginResponse Login(LoginRequest request);
    LoginResponse GetSession(Guid sessionId, Guid token);
    void Logout(Guid token);
    bool HasPermission(Roles role, string permission);
}
