using DarkKitchen.Application.DTOs.Client.Request;

namespace DarkKitchen.Application.Interfaces.Validarors;

public interface IClientValidator
{
    void ValidateForCreation(CreateClientRequest request);
}