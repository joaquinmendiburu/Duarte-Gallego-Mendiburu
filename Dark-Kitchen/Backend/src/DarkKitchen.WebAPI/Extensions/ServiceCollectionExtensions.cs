using System.Diagnostics.CodeAnalysis;
using DarkKitchen.ServerFactory;
using DarkKitchen.WebAPI.Converters;
using DarkKitchen.WebAPI.Filters.Exception;

namespace DarkKitchen.WebAPI.Extensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ExceptionFilter>();
        })
        .AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter()));
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddDarkKitchenServices(configuration.GetConnectionString("DefaultConnection")!);

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
        });

        return services;
    }
}
