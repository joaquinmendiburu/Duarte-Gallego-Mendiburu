using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Tests.Helpers;

public class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<TestEntity> TestEntities => Set<TestEntity>();
    public DbSet<TestChildEntity> TestChildEntities => Set<TestChildEntity>();
}
