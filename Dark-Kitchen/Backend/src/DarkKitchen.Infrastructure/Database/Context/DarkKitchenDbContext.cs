using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Database.Context;

[ExcludeFromCodeCoverage]
public class DarkKitchenDbContext(DbContextOptions<DarkKitchenDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
}
