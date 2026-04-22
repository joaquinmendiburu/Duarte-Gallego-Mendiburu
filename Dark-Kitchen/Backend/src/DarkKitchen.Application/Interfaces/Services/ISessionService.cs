using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.DTOs.Session.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Interfaces.Services;

public interface ISessionService
{
    User? GetUserByToken(Guid token);
    LoginResponse Login(LoginRequest request);
    void Logout(Guid token);
}
