using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Filters;

[TestClass]
public sealed class AuthorizationFilterTests
{
    private Mock<ISessionService> _sessionServiceMock = null!;
    private AuthorizationFilterContext _context = null!;
    private DefaultHttpContext _httpContext = null!;

    [TestInitialize]
    public void Initialize()
    {
        _sessionServiceMock = new Mock<ISessionService>();

        var services = new ServiceCollection();
        services.AddSingleton(_sessionServiceMock.Object);

        _httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };

        _context = new AuthorizationFilterContext(
            new ActionContext(_httpContext, new(), new()),
            []);
    }

    [TestMethod]
    public void OnAuthorization_WhenResultAlreadySet_ShouldNotModifyResult()
    {
        var existingResult = new ObjectResult(null) { StatusCode = 401 };
        _context.Result = existingResult;

        var filter = new AuthorizationFilterAttribute("SomePermission");
        filter.OnAuthorization(_context);

        Assert.AreSame(existingResult, _context.Result);
    }

    [TestMethod]
    public void OnAuthorization_WhenUserLoggedIsNull_ShouldReturn401()
    {
        var filter = new AuthorizationFilterAttribute("SomePermission");
        filter.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(StatusCodes.Status401Unauthorized, result.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenUserDoesNotHavePermission_ShouldReturn403()
    {
        var user = new User { Role = Roles.Client };
        _httpContext.Items[Item.UserLogged] = user;

        _sessionServiceMock
            .Setup(s => s.HasPermission(Roles.Client, "SomePermission"))
            .Returns(false);

        var filter = new AuthorizationFilterAttribute("SomePermission");
        filter.OnAuthorization(_context);

        var result = _context.Result as ObjectResult;
        Assert.IsNotNull(result);
        Assert.AreEqual(StatusCodes.Status403Forbidden, result.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenUserHasPermission_ShouldNotSetResult()
    {
        var user = new User { Role = Roles.Admin };
        _httpContext.Items[Item.UserLogged] = user;

        _sessionServiceMock
            .Setup(s => s.HasPermission(Roles.Admin, "SomePermission"))
            .Returns(true);

        var filter = new AuthorizationFilterAttribute("SomePermission");
        filter.OnAuthorization(_context);

        Assert.IsNull(_context.Result);
    }
}
