using DarkKitchen.Application.DTOs.User.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IUserValidator
{
    void ValidateForUserCreation(CreateUserRequest request);
}
