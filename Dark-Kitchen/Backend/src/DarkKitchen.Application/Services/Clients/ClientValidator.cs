using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Clients;

public sealed class ClientValidator : IClientValidator
{
    public void ValidateForCreation(CreateClientRequest request)
    {
        ValidateNullorEmpty(request);
    }

    private void ValidateNullorEmpty(CreateClientRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.FirstName))
        {
            throw new ValidationException("firstName", "El campo firstName es requerido");
        }

        if(string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new ValidationException("lastName", "El campo lastName es requerido");
        }

        if(request.LastName.Length < 3)
        {
            throw new ValidationException("lastName", "El campo lastName debe tener al menos 3 caracteres");
        }

        if(request.LastName.Length > 25)
        {
            throw new ValidationException("lastName", "El campo lastName no puede superar los 25 caracteres");
        }

        if(string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ValidationException("email", "El campo email es requerido");
        }

        if(!System.Net.Mail.MailAddress.TryCreate(request.Email, out _))
        {
            throw new ValidationException("email", "El campo email no tiene un formato válido");
        }

        if(string.IsNullOrWhiteSpace(request.CountryCode))
        {
            throw new ValidationException("countryCode", "El campo countryCode es requerido");
        }

        if(!System.Text.RegularExpressions.Regex.IsMatch(request.CountryCode, @"^[A-Z]{2}$"))
        {
            throw new ValidationException("countryCode", "El campo countryCode debe ser un código de dos letras mayúsculas");
        }

        var validIsoCodes = System.Globalization.CultureInfo
            .GetCultures(System.Globalization.CultureTypes.SpecificCultures)
            .Select(c => new System.Globalization.RegionInfo(c.Name).TwoLetterISORegionName)
            .ToHashSet();

        if(!validIsoCodes.Contains(request.CountryCode))
        {
            throw new ValidationException("countryCode", "El campo countryCode no es un código ISO 3166-1 válido");
        }

        if(string.IsNullOrWhiteSpace(request.Phone))
        {
            throw new ValidationException("phone", "El campo phone es requerido");
        }

        if(!request.Phone.All(char.IsDigit))
        {
            throw new ValidationException("phone", "El campo phone solo debe contener dígitos");
        }

        if(request.CountryCode == "UY" && request.Phone.Length != 9)
        {
            throw new ValidationException("phone", "El campo phone debe tener 9 dígitos para Uruguay");
        }

        if(request.CountryCode == "UY" && !request.Phone.StartsWith("09"))
        {
            throw new ValidationException("phone", "El campo phone debe comenzar con 09 para Uruguay");
        }

        if(string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ValidationException("password", "El campo password es requerido");
        }

        if(request.Password.Length < 15)
        {
            throw new ValidationException("password", "El campo password debe tener al menos 15 caracteres");
        }

        if(request.Password.Length > 25)
        {
            throw new ValidationException("password", "El campo password no puede superar los 25 caracteres");
        }

        if(!request.Password.Any(char.IsUpper) ||
            !request.Password.Any(char.IsLower) ||
            !request.Password.Any(char.IsDigit) ||
            (!request.Password.Any(char.IsSymbol) && !request.Password.Any(char.IsPunctuation)))
        {
            throw new ValidationException("password", "El campo password debe tener al menos una mayúscula, una minúscula, un número y un símbolo");
        }
    }
}