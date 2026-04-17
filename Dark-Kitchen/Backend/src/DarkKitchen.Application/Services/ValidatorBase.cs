using System.Text.RegularExpressions;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services;

public abstract class ValidatorBase
{
    protected static void ValidateNullOrEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException(fieldName, $"El campo {fieldName} es requerido");
        }
    }

    protected static void ValidateLength(string value, string fieldName, int min, int max)
    {
        if (value.Length < min || value.Length > max)
        {
            throw new ValidationException(fieldName, $"El campo {fieldName} debe tener entre {min} y {max} caracteres");
        }
    }

    protected static void ValidateRegex(string value, string fieldName, string pattern, string message)
    {
        if (!Regex.IsMatch(value, pattern))
        {
            throw new ValidationException(fieldName, message);
        }
    }
}
