using System.Diagnostics.CodeAnalysis;
using DarkKitchen.ServerFactory;

namespace DarkKitchen.WebAPI.Extensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddDarkKitchenServices(configuration.GetConnectionString("DefaultConnection")!);
        return services;
    }
}
