using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Clients;

public sealed class ClientValidator : ValidatorBase, IClientValidator
{
    public void ValidateForCreation(CreateClientRequest request)
    {
        ValidateRequiredFields(request);
        ValidateLengths(request);
        ValidateFormats(request);
        ValidatePasswordRules(request);
    }

    private void ValidateRequiredFields(CreateClientRequest request)
    {
        ValidateNullOrEmpty(request.FirstName, "firstName");
        ValidateNullOrEmpty(request.LastName, "lastName");
        ValidateNullOrEmpty(request.Email, "email");
        ValidateNullOrEmpty(request.CountryCode, "countryCode");
        ValidateNullOrEmpty(request.Phone, "phone");
        ValidateNullOrEmpty(request.Password, "password");
    }

    private void ValidateLengths(CreateClientRequest request)
    {
        ValidateLength(request.LastName, "lastName", 3, 25);
        ValidateLength(request.Password, "password", 15, 25);
    }

    private void ValidateFormats(CreateClientRequest request)
    {
        if(!System.Net.Mail.MailAddress.TryCreate(request.Email, out _))
        {
            throw new ValidationException("email", "El campo email no tiene un formato válido");
        }

        ValidateRegex(request.CountryCode, "countryCode", "^[A-Z]{2}$",
            "El campo countryCode debe ser un código de dos letras mayúsculas");

        var validIsoCodes = System.Globalization.CultureInfo
            .GetCultures(System.Globalization.CultureTypes.SpecificCultures)
            .Select(c => new System.Globalization.RegionInfo(c.Name).TwoLetterISORegionName)
            .ToHashSet();
        if(!validIsoCodes.Contains(request.CountryCode))
        {
            throw new ValidationException("countryCode", "El campo countryCode no es un código ISO 3166-1 válido");
        }

        ValidateRegex(request.Phone, "phone", @"^\d{4,12}$",
            "El campo phone no tiene un formato válido");

        if(request.CountryCode == "UY")
        {
            if(request.Phone.Length != 9)
            {
                throw new ValidationException("phone", "El campo phone debe tener 9 dígitos para Uruguay");
            }

            if(!request.Phone.StartsWith("09"))
            {
                throw new ValidationException("phone", "El campo phone debe comenzar con 09 para Uruguay");
            }
        }
    }

    private void ValidatePasswordRules(CreateClientRequest request)
    {
        var hasUpper = request.Password.Any(char.IsUpper);
        var hasLower = request.Password.Any(char.IsLower);
        var hasDigit = request.Password.Any(char.IsDigit);
        var hasSymbol = request.Password.Any(char.IsSymbol) || request.Password.Any(char.IsPunctuation);

        if(!hasUpper || !hasLower || !hasDigit || !hasSymbol)
        {
            throw new ValidationException("password",
                "El campo password debe tener al menos una mayúscula, una minúscula, un número y un símbolo");
        }

        if(HasSequentialNumbers(request.Password))
        {
            throw new ValidationException("password", "El campo password no puede contener secuencias numéricas");
        }
    }

    private static bool HasSequentialNumbers(string password)
    {
        for(var i = 0; i < password.Length - 2; i++)
        {
            if(char.IsDigit(password[i]) && char.IsDigit(password[i + 1]) && char.IsDigit(password[i + 2]))
            {
                var a = password[i] - '0';
                var b = password[i + 1] - '0';
                var c = password[i + 2] - '0';
                if((b == a + 1 && c == b + 1) || (b == a - 1 && c == b - 1))
                {
                    return true;
                }
            }
        }

        return false;
    }
}