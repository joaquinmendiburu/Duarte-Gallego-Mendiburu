using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Database.Context;

public class DarkKitchenDbContext(DbContextOptions<DarkKitchenDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
}
