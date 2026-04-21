using DarkKitchen.WebAPI.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Filters;

[TestClass]
public class ValidateProductImagesTests
{
    private ValidateProductImages _filter = null!;

    [TestInitialize]
    public void Setup()
    {
        _filter = new ValidateProductImages();
    }

    private static ActionExecutingContext BuildContext(IReadOnlyList<IFormFile> images)
    {
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        var arguments = new Dictionary<string, object?> { ["images"] = images };
        return new ActionExecutingContext(actionContext, [], arguments, new object());
    }

    [TestMethod]
    public void OnActionExecuting_WhenImageExceedsMaxSize_ShouldSetBadRequestResult()
    {
        var imageMock = new Mock<IFormFile>();
        imageMock.Setup(f => f.Length).Returns(600 * 1024);
        imageMock.Setup(f => f.ContentType).Returns("image/jpeg");

        var context = BuildContext([imageMock.Object]);

        _filter.OnActionExecuting(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void OnActionExecuting_WhenImageIsNotJpeg_ShouldSetBadRequestResult()
    {
        var imageMock = new Mock<IFormFile>();
        imageMock.Setup(f => f.Length).Returns(1024);
        imageMock.Setup(f => f.ContentType).Returns("image/png");

        var context = BuildContext([imageMock.Object]);

        _filter.OnActionExecuting(context);

        Assert.IsInstanceOfType(context.Result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void OnActionExecuting_WhenImagesAreValid_ShouldNotSetResult()
    {
        var imageMock = new Mock<IFormFile>();
        imageMock.Setup(f => f.Length).Returns(1024);
        imageMock.Setup(f => f.ContentType).Returns("image/jpeg");

        var context = BuildContext([imageMock.Object]);

        _filter.OnActionExecuting(context);

        Assert.IsNull(context.Result);
    }

    [TestMethod]
    public void OnActionExecuting_WhenImagesArgumentIsNotPresent_ShouldNotSetResult()
    {
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        var arguments = new Dictionary<string, object?> { ["images"] = null };
        var context = new ActionExecutingContext(actionContext, [], arguments, new object());

        _filter.OnActionExecuting(context);

        Assert.IsNull(context.Result);
    }
}
