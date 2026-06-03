using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.WebAPI.Filters;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.WebAPI.Filters.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthorizationFilterAttribute(string permission) : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if(context.Result != null)
        {
            return;
        }

        var userLogged = context.HttpContext.Items[Item.UserLogged];

        if(userLogged is null)
        {
            context.Result = FilterResults.Unauthorized("You are not authenticated");
            return;
        }

        var user = (User)userLogged;
        var sessionService = context.HttpContext.RequestServices.GetRequiredService<ISessionService>();

        if(!sessionService.HasPermission(user.Role, permission))
        {
            context.Result = FilterResults.Forbidden("You do not have permission to perform this action");
        }
    }
}
