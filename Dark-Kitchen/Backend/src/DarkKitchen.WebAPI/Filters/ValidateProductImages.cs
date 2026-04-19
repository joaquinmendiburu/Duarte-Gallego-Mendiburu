using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.WebAPI.Filters;

public class ValidateProductImages : ActionFilterAttribute
{
    private const long MaxSizeBytes = 500 * 1024;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments["images"] is not IReadOnlyList<IFormFile> images)
        {
            return;
        }

        foreach (var image in images)
        {
            if (image.Length > MaxSizeBytes)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    type = "VALIDATION_ERROR",
                    message = "Cada imagen debe pesar como máximo 500KB"
                });
                return;
            }

            if (image.ContentType != "image/jpeg")
            {
                context.Result = new BadRequestObjectResult(new
                {
                    type = "VALIDATION_ERROR",
                    message = "Solo se permiten imágenes en formato JPEG"
                });
                return;
            }
        }
    }
}
