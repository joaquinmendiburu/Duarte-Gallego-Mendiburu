namespace DarkKitchen.Domain.ValueObjects;

public record UserUpdate(
    string? FirstName,
    string? LastName,
    string? Email,
    string? CountryCode,
    string? Phone,
    string? Password
);
