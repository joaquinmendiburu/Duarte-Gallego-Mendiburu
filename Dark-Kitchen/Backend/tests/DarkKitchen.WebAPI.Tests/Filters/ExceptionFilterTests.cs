using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Filters.Exception;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.WebAPI.Tests.Filters;

[TestClass]
public sealed class ExceptionFilterTests
{
    private ExceptionFilter _filter = null!;

    [TestInitialize]
    public void Initialize()
    {
        _filter = new ExceptionFilter();
    }

    private static ExceptionContext GetExceptionContext(Exception exception)
    {
        var context = new ActionContext(
            new DefaultHttpContext(),
            new Microsoft.AspNetCore.Routing.RouteData(),
            new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());

        return new ExceptionContext(context, []) { Exception = exception };
    }

    public static IEnumerable<object[]> ExceptionCases()
    {
        yield return Case(new ValidationException("field", "invalid"), 400, "VALIDATION_ERROR");
        yield return Case(new EntityNotFoundException("not found"), 404, "NOT_FOUND");
        yield return Case(new EntityAlreadyExistsException("User", "email"), 409, "DUPLICATE_EMAIL");
        yield return Case(new SelfModificationException(), 403, "SELF_MODIFICATION");
        yield return Case(new SelfDeletionException(), 403, "SELF_DELETION");
        yield return Case(new Exception("unexpected"), 500, "INTERNAL_ERROR");
        yield return Case(new InvalidRequestException("Product with code BURG001 not found"), 400, "INVALID_REQUEST");
        yield return Case(new InactiveProductException("BURG001"), 409, "INACTIVE_PRODUCT");
        yield return Case(new InvalidStateTransitionException(OrderStatus.InTransit, OrderStatus.Pending), 409, "INVALID_STATE_TRANSITION");
        yield return Case(new ForbiddenOperationException("Only Admin can cancel orders"), 403, "FORBIDDEN");

        static object[] Case(Exception ex, int status, string type) => [ex, status, type];
    }

    [DataTestMethod]
    [DynamicData(nameof(ExceptionCases), DynamicDataSourceType.Method)]
    public void OnException_MapsExceptions_Correctly(Exception exception, int expectedStatus, string expectedType)
    {
        var context = GetExceptionContext(exception);

        _filter.OnException(context);

        var result = context.Result as ObjectResult;
        var type = result!.Value!.GetType().GetProperty("type")?.GetValue(result.Value) as string;

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedStatus, result.StatusCode);
        Assert.AreEqual(expectedType, type);
    }
}
