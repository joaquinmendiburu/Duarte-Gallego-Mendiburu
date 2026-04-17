using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Application.Automappers;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Clients;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;
using DarkKitchen.Infrastructure.Database.Context;
using DarkKitchen.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DarkKitchen.ServerFactory;

[ExcludeFromCodeCoverage]
public static class Factory
{
    public static IServiceCollection AddDarkKitchenServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<DbContext, DarkKitchenDbContext>(options =>
            options
                .UseSqlServer(connectionString)
                .LogTo(Console.WriteLine, LogLevel.Information));

        services.AddAutoMapper(cfg => cfg.AddProfile<ClientProfile>());

        services.AddScoped<IRepository<Client>, Repository<Client>>();

        services.AddScoped<IClientValidator, ClientValidator>();
        services.AddScoped<IClientService, ClientService>();

        return services;
    }
}
