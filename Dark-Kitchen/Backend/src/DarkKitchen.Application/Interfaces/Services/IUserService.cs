using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IUserService
{
    Task<UserResponse> CreateClient(CreateUserRequest request);
    Task<UserResponse> CreateInternalUser(CreateUserRequest request);
    Task<List<UserResponse>> GetAllUsers(string[]? roles = null, string? firstName = null, string? lastName = null);
    Task<UserResponse> UpdateUser(Guid id, UpdateUserRequest request, Guid currentUserId);
    Task DeleteUser(Guid id, Guid currentUserId);
    Task<IEnumerable<ClientOrderSummaryResponse>> GetClientOrders(Guid id, GetClientOrdersRequest request, Guid currentUserId);
}
