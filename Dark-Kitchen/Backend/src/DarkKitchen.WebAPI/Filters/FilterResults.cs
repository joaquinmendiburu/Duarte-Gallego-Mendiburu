using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Filters;

internal static class FilterResults
{
    internal static ObjectResult Unauthorized(string message) =>
        new(new { type = "UNAUTHENTICATED", message })
        {
            StatusCode = StatusCodes.Status401Unauthorized
        };

    internal static ObjectResult Forbidden(string message) =>
        new(new { type = "FORBIDDEN", message })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
}
