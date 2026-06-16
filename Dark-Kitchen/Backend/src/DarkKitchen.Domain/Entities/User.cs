using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.ValueObjects;

namespace DarkKitchen.Domain.Entities;

public sealed class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Roles Role { get; set; } = Roles.Client;
    public bool IsDeleted { get; set; } = false;

    public void ApplyUpdates(UserUpdate update)
    {
        if(!string.IsNullOrEmpty(update.FirstName))
        {
            FirstName = update.FirstName;
        }

        if(!string.IsNullOrEmpty(update.LastName))
        {
            LastName = update.LastName;
        }

        if(!string.IsNullOrEmpty(update.Email))
        {
            Email = update.Email;
        }

        if(!string.IsNullOrEmpty(update.CountryCode))
        {
            CountryCode = update.CountryCode;
        }

        if(!string.IsNullOrEmpty(update.Phone))
        {
            Phone = update.Phone;
        }

        if(!string.IsNullOrEmpty(update.Password))
        {
            Password = update.Password;
        }
    }
}
