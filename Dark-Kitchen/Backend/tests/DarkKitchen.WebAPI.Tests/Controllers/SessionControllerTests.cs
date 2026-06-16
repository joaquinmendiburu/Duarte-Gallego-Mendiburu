using DarkKitchen.Application.DTOs.Session.Request;
using DarkKitchen.Application.DTOs.Session.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class SessionControllerTests
{
    private Mock<ISessionService> _sessionServiceMock = null!;
    private SessionController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _sessionServiceMock = new Mock<ISessionService>();
        _controller = new SessionController(_sessionServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [TestMethod]
    public void Login_WhenValidCredentials_ShouldReturnCreated()
    {
        var request = new LoginRequest { Email = "admin@demo.com", Password = "Secure@Password1!" };
        var sessionId = Guid.NewGuid();
        var expectedResponse = new LoginResponse
        {
            Id = sessionId,
            Token = Guid.NewGuid(),
            Role = "Admin",
        };

        _sessionServiceMock
            .Setup(s => s.Login(request))
            .Returns(expectedResponse);

        var result = _controller.Login(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
        Assert.AreEqual(nameof(SessionController.GetById), created.ActionName);
        Assert.AreEqual(sessionId, created.RouteValues!["id"]);
    }

    [TestMethod]
    public void GetById_WhenSessionValid_ShouldReturnOk()
    {
        var sessionId = Guid.NewGuid();
        var token = Guid.NewGuid();
        var expectedResponse = new LoginResponse
        {
            Id = sessionId,
            Token = token,
            Role = "Client",
            UserId = Guid.NewGuid(),
        };

        _controller.HttpContext.Items[Item.SessionToken] = token;
        _sessionServiceMock
            .Setup(s => s.GetSession(sessionId, token))
            .Returns(expectedResponse);

        var result = _controller.GetById(sessionId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(expectedResponse, ok.Value);
        _sessionServiceMock.Verify(s => s.GetSession(sessionId, token), Times.Once);
    }

    [TestMethod]
    public void Logout_WhenValidSession_ShouldReturnNoContent()
    {
        var token = Guid.NewGuid();
        _controller.HttpContext.Items[Item.SessionToken] = token;

        var result = _controller.Logout();

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _sessionServiceMock.Verify(s => s.Logout(token), Times.Once);
    }
}
