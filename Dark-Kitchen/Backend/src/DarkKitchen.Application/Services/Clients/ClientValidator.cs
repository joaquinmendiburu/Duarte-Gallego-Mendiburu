using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Clients;

public class ClientValidator
{
    public void ValidateNullorEmpty(CreateClientRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName))
        {
            throw new ValidationException("firstName", "El campo firstName es requerido");
        }
    }
}