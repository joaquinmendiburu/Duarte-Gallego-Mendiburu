using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Application.Automappers;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.AuditLogs;
using DarkKitchen.Application.Services.DeliveryTypes;
using DarkKitchen.Application.Services.Importers;
using DarkKitchen.Application.Services.Orders;
using DarkKitchen.Application.Services.ProductImages;
using DarkKitchen.Application.Services.Products;
using DarkKitchen.Application.Services.PromotionProducts;
using DarkKitchen.Application.Services.Promotions;
using DarkKitchen.Application.Services.Reports;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.Application.Services.Users;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;
using DarkKitchen.Infrastructure.Database.Context;
using DarkKitchen.Infrastructure.Database.Seed;
using DarkKitchen.Infrastructure.Repositories;
using DarkKitchen.Infrastructure.Storage;
using DarkKitchen.Plugins.Runtime.Importers;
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

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<UserProfile>();
            cfg.AddProfile<ProductProfile>();
            cfg.AddProfile<PromotionProfile>();
            cfg.AddProfile<OrderProfile>();
            cfg.AddProfile<DeliveryTypeProfile>();
            cfg.AddProfile<AuditLogProfile>();
        });

        services.AddScoped<IRepository<Session>, Repository<Session>>();
        services.AddScoped<IRepository<User>, Repository<User>>();
        services.AddScoped<IRepository<Product>, Repository<Product>>();
        services.AddScoped<IRepository<ProductImage>, Repository<ProductImage>>();
        services.AddScoped<IRepository<Order>, Repository<Order>>();
        services.AddScoped<IRepository<OrderItem>, Repository<OrderItem>>();
        services.AddScoped<IRepository<Promotion>, Repository<Promotion>>();
        services.AddScoped<IRepository<DeliveryType>, Repository<DeliveryType>>();
        services.AddScoped<IRepository<AuditLog>, Repository<AuditLog>>();

        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IUserValidator, UserValidator>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IProductValidator, ProductValidator>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductImageService, ProductImageService>();

        services.AddScoped<IPromotionValidator, PromotionValidator>();
        services.AddScoped<IPromotionService, PromotionService>();
        services.AddScoped<IRepository<PromotionProduct>, Repository<PromotionProduct>>();
        services.AddScoped<IPromotionProductService, PromotionProductService>();

        services.AddScoped<IOrderValidator, OrderValidator>();
        services.AddScoped<IOrderService, OrderService>();

        services.AddScoped<IReportValidator, ReportValidator>();
        services.AddScoped<IReportService, ReportService>();

        services.AddScoped<IDeliveryTypeValidator, DeliveryTypeValidator>();
        services.AddScoped<IDeliveryTypeService, DeliveryTypeService>();

        var storagePath = Path.Combine(Directory.GetCurrentDirectory(), "storage");
        services.AddScoped<IImageStorage>(_ => new FileSystemImageStorage(storagePath));

        var pluginsPath = Path.Combine(Directory.GetCurrentDirectory(), "Plugins");
        services.AddScoped<IProductImporterLoader>(_ => new ProductImporterManager(pluginsPath));
        services.AddScoped<IProductImporterExecutor>(_ => new ProductImporterManager(pluginsPath));
        services.AddScoped<IImporterService, ImporterService>();

        services.AddScoped<IAuditLogValidator, AuditLogValidator>();
        services.AddScoped<IAuditLogService, AuditLogService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DarkKitchenDbContext>();
        await context.Database.MigrateAsync();
        await DbInitializer.SeedAsync(context);
    }
}
