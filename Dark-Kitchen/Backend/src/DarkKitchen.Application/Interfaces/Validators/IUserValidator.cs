using DarkKitchen.Application.DTOs.User.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IUserValidator
{
    void ValidateForClientCreation(CreateUserRequest request);
    void ValidateForInternalUserCreation(CreateUserRequest request);
    void ValidateForUserUpdate(UpdateUserRequest request);
}
