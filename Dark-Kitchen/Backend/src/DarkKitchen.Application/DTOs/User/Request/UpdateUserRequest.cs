namespace DarkKitchen.Application.DTOs.User.Request;

public sealed record UpdateUserRequest
{
    public string? FirstName { get; init; } = string.Empty;
    public string? LastName { get; init; } = string.Empty;
    public string? Email { get; init; } = string.Empty;
    public string? CountryCode { get; init; } = string.Empty;
    public string? Phone { get; init; } = string.Empty;
    public string? Password { get; init; }
}
