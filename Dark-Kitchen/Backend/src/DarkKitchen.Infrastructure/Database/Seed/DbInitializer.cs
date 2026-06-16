using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Infrastructure.Database.Context;

namespace DarkKitchen.Infrastructure.Database.Seed;

[ExcludeFromCodeCoverage]
public static class DbInitializer
{
    private const string AdminEmail = "admin@darkkitchen.com";

    private static readonly (string Name, decimal ShippingCost, string? LegacyName)[] DeliveryTypeSeeds =
    [
        ("Express Delivery", 250m, "express"),
        ("Same-Day Delivery", 200m, null),
        ("Next-Day Delivery", 180m, "24hs"),
    ];

    public static async Task SeedAsync(DarkKitchenDbContext context)
    {
        SeedDeliveryTypes(context);
        SeedAdmin(context);
        await context.SaveChangesAsync();
    }

    private static void SeedDeliveryTypes(DarkKitchenDbContext context)
    {
        var existing = context.DeliveryTypes.ToList();

        foreach(var (name, shippingCost, legacyName) in DeliveryTypeSeeds)
        {
            var byNewName = FindByNormalizedName(existing, name);
            if(byNewName is not null)
            {
                if(byNewName.Name != name)
                {
                    byNewName.Name = name;
                }

                continue;
            }

            var byLegacyName = legacyName is null
                ? null
                : FindByNormalizedName(existing, legacyName);
            if(byLegacyName is not null)
            {
                byLegacyName.Name = name;
                byLegacyName.ShippingCost = shippingCost;
                byLegacyName.IsActive = true;
                continue;
            }

            context.DeliveryTypes.Add(new DeliveryType
            {
                Name = name,
                ShippingCost = shippingCost,
                IsActive = true,
            });
        }
    }

    private static void SeedAdmin(DarkKitchenDbContext context)
    {
        if(context.Users.Any(u => u.Email == AdminEmail))
        {
            return;
        }

        context.Users.Add(new User
        {
            FirstName = "System",
            LastName = "Administrator",
            Email = AdminEmail,
            Password = "SecurePassword@1357",
            CountryCode = "UY",
            Phone = "099999999",
            Role = Roles.Admin,
            IsDeleted = false,
        });
    }

    private static DeliveryType? FindByNormalizedName(List<DeliveryType> entities, string name)
    {
        var normalizedName = name.Trim();

        return entities.FirstOrDefault(dt =>
            string.Equals(dt.Name.Trim(), normalizedName, StringComparison.OrdinalIgnoreCase));
    }
}
