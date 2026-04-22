using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.DTOs.Session.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services;

public sealed class SessionService(
    IRepository<Session> sessionRepository,
    IRepository<User> userRepository) : ISessionService
{
    private readonly IRepository<Session> _sessionRepository = sessionRepository;
    private readonly IRepository<User> _userRepository = userRepository;

    public User? GetUserByToken(Guid token)
    {
        var session = _sessionRepository.GetAll().FirstOrDefault(s => s.Token == token);
        if (session is null)
        {
            return null;
        }

        return _userRepository.GetAll().FirstOrDefault(u => u.Id == session.UserId && !u.IsDeleted);
    }

    public LoginResponse Login(LoginRequest request)
    {
        var user = _userRepository
            .GetAll()
            .FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password && !u.IsDeleted);

        if (user is null)
        {
            throw new EntityNotFoundException("Credenciales inválidas");
        }

        var session = new Session { UserId = user.Id };
        _sessionRepository.Add(session);

        return new LoginResponse { Token = session.Token };
    }

    public void Logout(Guid token)
    {
        var session = _sessionRepository.GetAll().FirstOrDefault(s => s.Token == token);

        if (session is null)
        {
            throw new EntityNotFoundException("Sesión no encontrada");
        }

        _sessionRepository.Delete(session);
    }
}
