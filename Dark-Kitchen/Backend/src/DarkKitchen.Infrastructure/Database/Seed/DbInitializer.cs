using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Infrastructure.Database.Context;

namespace DarkKitchen.Infrastructure.Database.Seed;

[ExcludeFromCodeCoverage]
public static class DbInitializer
{
    public static async Task SeedAsync(DarkKitchenDbContext context)
    {
        var hasDeliveryTypes = context.DeliveryTypes.Any();
        var hasAdmin = context.Users.Any(u => u.Email == "admin@darkkitchen.com");

        if (hasDeliveryTypes && hasAdmin)
        {
            Console.WriteLine("Database already seeded.");
            return;
        }

        if (!hasDeliveryTypes)
        {
            context.DeliveryTypes.AddRange(
                new DeliveryType { Name = "express", ShippingCost = 200m, IsActive = true },
                new DeliveryType { Name = "24hs",    ShippingCost = 100m, IsActive = true });
        }

        if (!hasAdmin)
        {
            context.Users.Add(new User
            {
                FirstName = "System",
                LastName = "Administrator",
                Email = "admin@darkkitchen.com",
                Password = "Admin123!",
                CountryCode = "UY",
                Phone = "000000000",
                Role = Roles.Admin,
                IsDeleted = false
            });
        }

        await context.SaveChangesAsync();
    }
}
