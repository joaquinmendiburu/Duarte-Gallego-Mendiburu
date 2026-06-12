using System.Linq.Expressions;
using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Sessions;

[TestClass]
public class SessionServiceTests
{
    private Mock<IRepository<Session>> _sessionRepositoryMock = null!;
    private Mock<IRepository<User>> _userRepositoryMock = null!;
    private ISessionService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _sessionRepositoryMock = new Mock<IRepository<Session>>();
        _userRepositoryMock = new Mock<IRepository<User>>();
        _service = new SessionService(_sessionRepositoryMock.Object, _userRepositoryMock.Object);

        _sessionRepositoryMock
            .Setup(r => r.Add(It.IsAny<Session>()))
            .Returns((Session s) => s);
    }

    [TestMethod]
    public void GetUserByToken_WhenSessionNotFound_ShouldReturnNull()
    {
        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([]);

        var result = _service.GetUserByToken(Guid.NewGuid());

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetUserByToken_WhenSessionFoundButUserDeleted_ShouldReturnNull()
    {
        var token = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var session = new Session { Token = token, UserId = userId };
        var deletedUser = new User { Id = userId, IsDeleted = true };

        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([session]);
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([]);

        var result = _service.GetUserByToken(token);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetUserByToken_WhenSessionAndUserValid_ShouldReturnUser()
    {
        var token = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var session = new Session { Token = token, UserId = userId };
        var user = new User { Id = userId, IsDeleted = false };

        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([session]);
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([user]);

        var result = _service.GetUserByToken(token);

        Assert.AreEqual(user, result);
    }

    [TestMethod]
    public void Login_WhenCredentialsInvalid_ShouldThrowEntityNotFoundException()
    {
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([]);

        var ex = Assert.ThrowsException<EntityNotFoundException>(
            () => _service.Login(new LoginRequest { Email = "x@x.com", Password = "wrong" }));

        Assert.AreEqual("Invalid credentials", ex.Message);
    }

    [TestMethod]
    public void Login_WhenCredentialsValid_ShouldReturnToken()
    {
        var user = new User { Email = "admin@demo.com", Password = "pass", IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([user]);

        var result = _service.Login(new LoginRequest { Email = "admin@demo.com", Password = "pass" });

        Assert.AreNotEqual(Guid.Empty, result.Token);
    }

    [TestMethod]
    public void Login_WhenCredentialsValid_ShouldReturnSessionId()
    {
        var user = new User { Email = "admin@demo.com", Password = "pass", IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([user]);

        var result = _service.Login(new LoginRequest { Email = "admin@demo.com", Password = "pass" });

        Assert.AreNotEqual(Guid.Empty, result.Id);
    }

    [TestMethod]
    public void Login_WhenCredentialsValid_ShouldReturnUserId()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "admin@demo.com", Password = "pass", IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([user]);

        var result = _service.Login(new LoginRequest { Email = "admin@demo.com", Password = "pass" });

        Assert.AreEqual(user.Id, result.UserId);
    }

    [TestMethod]
    public void Login_WhenCredentialsValid_ShouldCreateSession()
    {
        var user = new User { Email = "admin@demo.com", Password = "pass", IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([user]);

        _service.Login(new LoginRequest { Email = "admin@demo.com", Password = "pass" });

        _sessionRepositoryMock.Verify(r => r.Add(It.Is<Session>(s => s.UserId == user.Id)), Times.Once);
    }

    [TestMethod]
    public void Logout_WhenSessionNotFound_ShouldThrowEntityNotFoundException()
    {
        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([]);

        var ex = Assert.ThrowsException<EntityNotFoundException>(
            () => _service.Logout(Guid.NewGuid()));

        Assert.AreEqual("Session not found", ex.Message);
    }

    [TestMethod]
    public void GetSession_WhenSessionAndUserValid_ShouldReturnRoleFromDatabase()
    {
        var sessionId = Guid.NewGuid();
        var token = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var session = new Session { Id = sessionId, Token = token, UserId = userId };
        var user = new User { Id = userId, Role = Roles.Client, IsDeleted = false };

        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([session]);
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([user]);

        var result = _service.GetSession(sessionId, token);

        Assert.AreEqual(sessionId, result.Id);
        Assert.AreEqual(token, result.Token);
        Assert.AreEqual("Client", result.Role);
        Assert.AreEqual(userId, result.UserId);
    }

    [TestMethod]
    public void GetSession_WhenSessionNotFound_ShouldThrowEntityNotFoundException()
    {
        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([]);

        var ex = Assert.ThrowsException<EntityNotFoundException>(
            () => _service.GetSession(Guid.NewGuid(), Guid.NewGuid()));

        Assert.AreEqual("Session not found", ex.Message);
    }

    [TestMethod]
    public void GetSession_WhenUserDeleted_ShouldThrowEntityNotFoundException()
    {
        var sessionId = Guid.NewGuid();
        var token = Guid.NewGuid();
        var session = new Session { Id = sessionId, Token = token, UserId = Guid.NewGuid() };

        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([session]);
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns([]);

        var ex = Assert.ThrowsException<EntityNotFoundException>(
            () => _service.GetSession(sessionId, token));

        Assert.AreEqual("Session not found", ex.Message);
    }

    [TestMethod]
    public void Logout_WhenSessionFound_ShouldDeleteSession()
    {
        var token = Guid.NewGuid();
        var session = new Session { Token = token };

        _sessionRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>()))
            .Returns([session]);

        _service.Logout(token);

        _sessionRepositoryMock.Verify(r => r.Delete(session), Times.Once);
    }

    [TestMethod]
    public void HasPermission_WhenRoleHasPermission_ShouldReturnTrue()
    {
        var result = _service.HasPermission(Roles.Admin, Permission.CreateUser);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void HasPermission_WhenRoleDoesNotHavePermission_ShouldReturnFalse()
    {
        var result = _service.HasPermission(Roles.Client, Permission.CreateUser);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherHasLogoutPermission_ShouldReturnTrue()
    {
        var result = _service.HasPermission(Roles.Dispatcher, Permission.Logout);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherUpdateOrderState_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Dispatcher, Permission.UpdateOrderState));
    }

    [TestMethod]
    public void HasPermission_WhenClientUpdateOrderState_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Client, Permission.UpdateOrderState));
    }

    [TestMethod]
    public void HasPermission_WhenAdminGetReports_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Admin, Permission.GetReports));
    }

    [TestMethod]
    public void HasPermission_WhenClientGetReports_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Client, Permission.GetReports));
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherGetReports_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Dispatcher, Permission.GetReports));
    }

    [TestMethod]
    public void HasPermission_WhenRoleNotInDictionary_ShouldReturnFalse()
    {
        var result = _service.HasPermission((Roles)999, Permission.CreateUser);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetUserByToken_WhenSessionFoundButUserNotExists_ShouldReturnNull()
    {
        var token = Guid.NewGuid();
        var session = new Session { Token = token, UserId = Guid.NewGuid() };

        _sessionRepositoryMock.Setup(r => r.GetAll(It.IsAny<Expression<Func<Session, bool>>>())).Returns([session]);
        _userRepositoryMock.Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>())).Returns([]);

        Assert.IsNull(_service.GetUserByToken(token));
    }

    [TestMethod]
    public void Login_WhenUserIsDeleted_ShouldThrowEntityNotFoundException()
    {
        var user = new User { Email = "admin@demo.com", Password = "pass", IsDeleted = true };

        _userRepositoryMock.Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>())).Returns([]);

        var ex = Assert.ThrowsException<EntityNotFoundException>(
            () => _service.Login(new LoginRequest { Email = "admin@demo.com", Password = "pass" }));

        Assert.AreEqual("Invalid credentials", ex.Message);
    }

    [TestMethod]
    public void HasPermission_WhenAdminGetDeliveryTypes_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Admin, Permission.GetDeliveryTypes));
    }

    [TestMethod]
    public void HasPermission_WhenClientGetDeliveryTypes_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Client, Permission.GetDeliveryTypes));
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherGetDeliveryTypes_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Dispatcher, Permission.GetDeliveryTypes));
    }

    [TestMethod]
    public void HasPermission_WhenAdminCreateDeliveryType_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Admin, Permission.CreateDeliveryType));
    }

    [TestMethod]
    public void HasPermission_WhenClientCreateDeliveryType_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Client, Permission.CreateDeliveryType));
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherCreateDeliveryType_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Dispatcher, Permission.CreateDeliveryType));
    }

    [TestMethod]
    public void HasPermission_WhenAdminEditDeliveryType_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Admin, Permission.EditDeliveryType));
    }

    [TestMethod]
    public void HasPermission_WhenClientEditDeliveryType_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Client, Permission.EditDeliveryType));
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherEditDeliveryType_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Dispatcher, Permission.EditDeliveryType));
    }

    [TestMethod]
    public void HasPermission_WhenAdminGetAuditLogs_ShouldReturnTrue()
    {
        Assert.IsTrue(_service.HasPermission(Roles.Admin, Permission.GetAuditLogs));
    }

    [TestMethod]
    public void HasPermission_WhenClientGetAuditLogs_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Client, Permission.GetAuditLogs));
    }

    [TestMethod]
    public void HasPermission_WhenDispatcherGetAuditLogs_ShouldReturnFalse()
    {
        Assert.IsFalse(_service.HasPermission(Roles.Dispatcher, Permission.GetAuditLogs));
    }
}
