using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.WebAPI.Filters.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthorizationFilterAttribute(string permission) : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.Result != null)
        {
            return;
        }

        var userLogged = context.HttpContext.Items[Item.UserLogged];

        if (userLogged is null)
        {
            context.Result = new ObjectResult(new
            {
                type = "UNAUTHENTICATED",
                message = "You are not authenticated"
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        var user = (User)userLogged;
        var sessionService = context.HttpContext.RequestServices.GetRequiredService<ISessionService>();

        if (!sessionService.HasPermission(user.Role, permission))
        {
            context.Result = new ObjectResult(new
            {
                type = "FORBIDDEN",
                message = "You do not have permission to perform this action"
            })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
