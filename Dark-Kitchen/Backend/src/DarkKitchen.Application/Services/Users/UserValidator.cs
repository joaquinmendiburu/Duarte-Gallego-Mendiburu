using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Users;

public sealed class UserValidator : ValidatorBase, IUserValidator
{
    private static readonly HashSet<string> IsoCountryCodes = GetIsoCountryCodes();
    private static readonly HashSet<string> ValidInternalRoles = ["Admin", "Dispatcher"];

    public void ValidateForClientCreation(CreateUserRequest request)
    {
        ValidateCommonFields(request);
    }

    public void ValidateForInternalUserCreation(CreateUserRequest request)
    {
        ValidateCommonFields(request);
        ValidateInternalUserRole(request.Role);
    }

    public void ValidateForUserUpdate(UpdateUserRequest request)
    {
        ValidateAtLeastOneField(request);
        ValidateUpdateFormats(request);
    }

    private void ValidateCommonFields(CreateUserRequest request)
    {
        ValidateRequiredFields(request);
        ValidateLengths(request);
        ValidateFormats(request);
        ValidatePasswordRules(request.Password);
    }

    private void ValidateRequiredFields(CreateUserRequest request)
    {
        ValidateNullOrEmpty(request.FirstName, "firstName");
        ValidateNullOrEmpty(request.LastName, "lastName");
        ValidateNullOrEmpty(request.Email, "email");
        ValidateNullOrEmpty(request.CountryCode, "countryCode");
        ValidateNullOrEmpty(request.Phone, "phone");
        ValidateNullOrEmpty(request.Password, "password");
    }

    private void ValidateLengths(CreateUserRequest request)
    {
        ValidateLength(request.LastName, "lastName", 3, 25);
        ValidateLength(request.Password, "password", 15, 25);
    }

    private void ValidateFormats(CreateUserRequest request)
    {
        ValidateEmail(request.Email);
        ValidateCountryCode(request.CountryCode);
        ValidatePhone(request.Phone, request.CountryCode);
    }

    private void ValidateEmail(string email)
    {
        if(!System.Net.Mail.MailAddress.TryCreate(email, out _))
        {
            throw new ValidationException("email", "El campo email no tiene un formato válido");
        }
    }

    private void ValidateCountryCode(string countryCode)
    {
        ValidateCountryCodeFormat(countryCode);
        ValidateCountryCodeIso(countryCode);
    }

    private void ValidateCountryCodeFormat(string countryCode)
    {
        ValidateRegex(
            countryCode,
            "countryCode",
            "^[A-Z]{2}$",
            "El campo countryCode debe ser un código de dos letras mayúsculas");
    }

    private void ValidateCountryCodeIso(string countryCode)
    {
        if(!IsoCountryCodes.Contains(countryCode))
        {
            throw new ValidationException("countryCode", "El campo countryCode no es un código ISO 3166-1 válido");
        }
    }

    private void ValidatePhone(string phone, string countryCode)
    {
        ValidatePhoneFormat(phone);

        if(countryCode == "UY")
        {
            ValidateUruguayPhone(phone);
        }
    }

    private void ValidatePhoneFormat(string phone)
    {
        ValidateRegex(
            phone,
            "phone",
            @"^\d{4,12}$",
            "El campo phone no tiene un formato válido");
    }

    private void ValidateUruguayPhone(string phone)
    {
        if(phone.Length != 9)
        {
            throw new ValidationException("phone", "El campo phone debe tener 9 dígitos para Uruguay");
        }

        if(!phone.StartsWith("09"))
        {
            throw new ValidationException("phone", "El campo phone debe comenzar con 09 para Uruguay");
        }
    }

    private void ValidatePasswordRules(string password)
    {
        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);
        var hasSymbol = password.Any(char.IsSymbol) || password.Any(char.IsPunctuation);

        if(!hasUpper || !hasLower || !hasDigit || !hasSymbol)
        {
            throw new ValidationException("password",
                "El campo password debe tener al menos una mayúscula, una minúscula, un número y un símbolo");
        }
    }

    private void ValidateInternalUserRole(string role)
    {
        if(!ValidInternalRoles.Contains(role))
        {
            throw new ValidationException("role", "El campo role debe ser 'Admin' o 'Dispatcher'");
        }
    }

    private static void ValidateAtLeastOneField(UpdateUserRequest request)
    {
        if(string.IsNullOrEmpty(request.FirstName) &&
            string.IsNullOrEmpty(request.LastName) &&
            string.IsNullOrEmpty(request.Email) &&
            string.IsNullOrEmpty(request.CountryCode) &&
            string.IsNullOrEmpty(request.Phone) &&
            string.IsNullOrEmpty(request.Password))
        {
            throw new ValidationException("request", "Debe enviar al menos un campo para actualizar");
        }
    }

    private void ValidateUpdateFormats(UpdateUserRequest request)
    {
        if(!string.IsNullOrEmpty(request.LastName))
        {
            ValidateLength(request.LastName, "lastName", 3, 25);
        }

        if(!string.IsNullOrEmpty(request.Email))
        {
            ValidateEmail(request.Email);
        }

        if(!string.IsNullOrEmpty(request.CountryCode))
        {
            ValidateCountryCode(request.CountryCode);
        }

        ValidatePhoneIfProvided(request.Phone, request.CountryCode);

        if(!string.IsNullOrEmpty(request.Password))
        {
            ValidateLength(request.Password, "password", 15, 25);
            ValidatePasswordRules(request.Password);
        }
    }

    private void ValidatePhoneIfProvided(string? phone, string? countryCode)
    {
        if(string.IsNullOrEmpty(phone))
        {
            return;
        }

        if(string.IsNullOrEmpty(countryCode))
        {
            throw new ValidationException("countryCode", "Si modifica phone, debe enviar countryCode también");
        }

        ValidatePhone(phone, countryCode);
    }

    private static HashSet<string> GetIsoCountryCodes()
    {
        return System.Globalization.CultureInfo
            .GetCultures(System.Globalization.CultureTypes.SpecificCultures)
            .Select(c => new System.Globalization.RegionInfo(c.Name).TwoLetterISORegionName)
            .ToHashSet();
    }
}
