using DarkKitchen.Application.DTOs.Client.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IClientValidator
{
    void ValidateForCreation(CreateClientRequest request);
}
