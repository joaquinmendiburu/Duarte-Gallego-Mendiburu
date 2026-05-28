using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Filters;

[TestClass]
public class AuthenticationFilterAttributeTests
{
    private AuthenticationFilterAttribute _filter = null!;
    private Mock<ISessionService> _sessionServiceMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _filter = new AuthenticationFilterAttribute();
        _sessionServiceMock = new Mock<ISessionService>();
    }

    private AuthorizationFilterContext BuildContext(string? authorizationHeader)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_sessionServiceMock.Object);
        var serviceProvider = services.BuildServiceProvider();

        var httpContext = new DefaultHttpContext { RequestServices = serviceProvider };

        if(authorizationHeader != null)
        {
            httpContext.Request.Headers.Authorization = authorizationHeader;
        }

        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        return new AuthorizationFilterContext(actionContext, []);
    }

    [TestMethod]
    public void OnAuthorization_WhenHeaderIsEmpty_ShouldReturn401()
    {
        var context = BuildContext(null);

        _filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status401Unauthorized, ((ObjectResult)context.Result).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenHeaderIsNotAGuid_ShouldReturn401()
    {
        var invalidToken = "not-a-guid";
        var context = BuildContext($"Bearer {invalidToken}");

        _filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status401Unauthorized, ((ObjectResult)context.Result).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenSessionNotFound_ShouldReturn401()
    {
        _sessionServiceMock.Setup(s => s.GetUserByToken(It.IsAny<Guid>())).Returns((User?)null);
        var token = Guid.NewGuid();
        var context = BuildContext($"Bearer {token}");

        _filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status401Unauthorized, ((ObjectResult)context.Result).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenTokenIsValid_ShouldStoreUserAndTokenInItemsAndNotSetResult()
    {
        var token = Guid.NewGuid();
        var user = new User { Role = Roles.Admin };
        _sessionServiceMock.Setup(s => s.GetUserByToken(token)).Returns(user);
        var context = BuildContext($"Bearer {token}");

        _filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
        Assert.AreEqual(user, context.HttpContext.Items[Item.UserLogged]);
        Assert.AreEqual(token, context.HttpContext.Items[Item.SessionToken]);
    }

    [TestMethod]
    public void OnAuthorization_WhenHeaderDoesNotHaveBearerPrefix_ShouldReturn401()
    {
        var token = Guid.NewGuid();
        var context = BuildContext(token.ToString());

        _filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status401Unauthorized, ((ObjectResult)context.Result).StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenBearerSchemeIsLowercase_ShouldStoreUserAndTokenInItemsAndNotSetResult()
    {
        var token = Guid.NewGuid();
        var user = new User { Role = Roles.Admin };
        _sessionServiceMock.Setup(s => s.GetUserByToken(token)).Returns(user);
        var context = BuildContext($"bearer {token}");

        _filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
        Assert.AreEqual(user, context.HttpContext.Items[Item.UserLogged]);
        Assert.AreEqual(token, context.HttpContext.Items[Item.SessionToken]);
    }

    [TestMethod]
    public void OnAuthorization_WhenBearerHasExtraWhitespaceAroundToken_ShouldStoreUserAndTokenInItemsAndNotSetResult()
    {
        var token = Guid.NewGuid();
        var user = new User { Role = Roles.Admin };
        _sessionServiceMock.Setup(s => s.GetUserByToken(token)).Returns(user);
        var context = BuildContext($"Bearer    {token}   ");

        _filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
        Assert.AreEqual(user, context.HttpContext.Items[Item.UserLogged]);
        Assert.AreEqual(token, context.HttpContext.Items[Item.SessionToken]);
    }

    [TestMethod]
    public void OnAuthorization_WhenBearerTokenIsEmpty_ShouldReturn401()
    {
        var context = BuildContext("Bearer ");

        _filter.OnAuthorization(context);

        Assert.IsInstanceOfType(context.Result, typeof(ObjectResult));
        Assert.AreEqual(StatusCodes.Status401Unauthorized, ((ObjectResult)context.Result).StatusCode);
    }
}
