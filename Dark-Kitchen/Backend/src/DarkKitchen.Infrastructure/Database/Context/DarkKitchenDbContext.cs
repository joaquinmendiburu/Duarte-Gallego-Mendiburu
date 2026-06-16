using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Database.Context;

[ExcludeFromCodeCoverage]
public class DarkKitchenDbContext(DbContextOptions<DarkKitchenDbContext> options) : DbContext(options)
{
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromotionProduct> PromotionProducts => Set<PromotionProduct>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<DeliveryType> DeliveryTypes => Set<DeliveryType>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Promotion>()
            .HasMany(p => p.Products)
            .WithMany()
            .UsingEntity<PromotionProduct>(
                r => r.HasOne(pp => pp.Product).WithMany().HasForeignKey(pp => pp.ProductId),
                l => l.HasOne(pp => pp.Promotion).WithMany(p => p.PromotionProducts).HasForeignKey(pp => pp.PromotionId),
                j => j.HasKey(pp => pp.Id));

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .OwnsOne(o => o.Address);

        modelBuilder.Entity<AuditLog>()
            .Property(a => a.EntityName)
            .HasConversion<string>();

        modelBuilder.Entity<AuditLog>()
            .Property(a => a.Action)
            .HasConversion<string>();
    }
}
