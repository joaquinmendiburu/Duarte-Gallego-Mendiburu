using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.WebAPI.Filters.Exception;

public sealed class ExceptionFilter : IExceptionFilter
{
    private static readonly Dictionary<Type, (int StatusCode, string Type)> _errors = new()
    {
        [typeof(ValidationException)] = (StatusCodes.Status400BadRequest, "VALIDATION_ERROR"),
        [typeof(EntityNotFoundException)] = (StatusCodes.Status404NotFound, "NOT_FOUND"),
        [typeof(EntityAlreadyExistsException)] = (StatusCodes.Status409Conflict, "DUPLICATE_EMAIL"),
        [typeof(EntityAlreadyAssociatedException)] = (StatusCodes.Status409Conflict, "PRODUCT_ALREADY_ASSOCIATED"),
        [typeof(RelationNotFoundException)] = (StatusCodes.Status404NotFound, "RELATION_NOT_FOUND"),
        [typeof(SelfModificationException)] = (StatusCodes.Status403Forbidden, "SELF_MODIFICATION"),
        [typeof(SelfDeletionException)] = (StatusCodes.Status403Forbidden, "SELF_DELETION"),
        [typeof(InvalidRequestException)] = (StatusCodes.Status400BadRequest, "INVALID_REQUEST"),
        [typeof(InactiveProductException)] = (StatusCodes.Status409Conflict, "INACTIVE_PRODUCT"),
        [typeof(InvalidStateTransitionException)] = (StatusCodes.Status409Conflict, "INVALID_STATE_TRANSITION"),
        [typeof(ForbiddenOperationException)] = (StatusCodes.Status403Forbidden, "FORBIDDEN")
    };

    public void OnException(ExceptionContext context)
    {
        if(!_errors.TryGetValue(context.Exception.GetType(), out var error))
        {
            context.Result = new ObjectResult(new
            {
                type = "INTERNAL_ERROR",
                message = "There was an error when processing the request"
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
            return;
        }

        context.Result = new ObjectResult(new
        {
            type = error.Type,
            message = context.Exception.Message
        })
        {
            StatusCode = error.StatusCode
        };
    }
}
