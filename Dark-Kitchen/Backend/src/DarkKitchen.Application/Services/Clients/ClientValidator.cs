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
    }
}