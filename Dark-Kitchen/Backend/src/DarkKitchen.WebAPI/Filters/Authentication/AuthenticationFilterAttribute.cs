using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;

namespace DarkKitchen.WebAPI.Filters.Authentication;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthenticationFilterAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var authorizationHeader = context.HttpContext.Request.Headers[HeaderNames.Authorization].ToString();

        if(!IsHeaderPresent(authorizationHeader, context))
        {
            return;
        }

        if(!IsHeaderValidToken(authorizationHeader, context, out var token))
        {
            return;
        }

        var user = GetUserByToken(token, context);

        if(user is null)
        {
            context.Result = new ObjectResult(new
            {
                type = "UNAUTHENTICATED",
                message = "No active session was found for the provided token"
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        context.HttpContext.Items[Item.UserLogged] = user;
        context.HttpContext.Items[Item.SessionToken] = token;
    }

    private bool IsHeaderPresent(string authorizationHeader, AuthorizationFilterContext context)
    {
        if(!string.IsNullOrEmpty(authorizationHeader))
        {
            return true;
        }

        context.Result = new ObjectResult(new
        {
            type = "UNAUTHENTICATED",
            message = "You are not authenticated"
        })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
        return false;
    }

    private bool IsHeaderValidToken(string authorizationHeader, AuthorizationFilterContext context, out Guid token)
    {
        token = Guid.Empty;
        const string bearerPrefix = "Bearer ";

        if(authorizationHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var rawToken = authorizationHeader[bearerPrefix.Length..].Trim();

            if(Guid.TryParse(rawToken, out token))
            {
                return true;
            }
        }

        context.Result = new ObjectResult(new
        {
            type = "UNAUTHENTICATED",
            message = "The provided token is not valid"
        })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };
        return false;
    }

    private User? GetUserByToken(Guid token, AuthorizationFilterContext context)
    {
        var sessionService = context.HttpContext.RequestServices.GetRequiredService<ISessionService>();
        return sessionService.GetUserByToken(token);
    }
}
