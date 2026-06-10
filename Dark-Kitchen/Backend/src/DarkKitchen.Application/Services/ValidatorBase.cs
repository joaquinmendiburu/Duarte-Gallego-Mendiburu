using System.Globalization;
using System.Text.RegularExpressions;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services;

public abstract class ValidatorBase
{
    protected static void ValidateNullOrEmpty(string? value, string fieldName)
    {
        if(string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException(fieldName, $"{fieldName} is required");
        }
    }

    protected static void ValidateLength(string value, string fieldName, int min, int max)
    {
        if(value.Length < min || value.Length > max)
        {
            throw new ValidationException(
                fieldName,
                $"{fieldName} must have between {min} and {max} characters");
        }
    }

    protected static void ValidateRegex(
        string value,
        string fieldName,
        string pattern,
        string message)
    {
        if(!Regex.IsMatch(value, pattern))
        {
            throw new ValidationException(fieldName, message);
        }
    }

    protected static DateOnly ValidateDateFormat(string value, string fieldName)
    {
        if(
            !DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                null,
                System.Globalization.DateTimeStyles.None,
                out var date)
        )
        {
            throw new ValidationException(
                fieldName,
                $"{fieldName} must have the format yyyy-MM-dd");
        }

        return date;
    }

    protected static DateTime ValidateIso8601DateTime(string value, string fieldName)
    {
        if(
            !DateTime.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal,
                out var dateTime)
        )
        {
            throw new ValidationException(
                fieldName,
                $"{fieldName} must be a valid date-time (ISO 8601)");
        }

        return dateTime;
    }
}
