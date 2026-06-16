using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Tests.Helpers;

public class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<TestEntity> TestEntities => Set<TestEntity>();
    public DbSet<TestChildEntity> TestChildEntities => Set<TestChildEntity>();
    public DbSet<TestGrandChildEntity> TestGrandChildEntities => Set<TestGrandChildEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TestEntity>()
            .HasMany(e => e.Children)
            .WithOne()
            .HasForeignKey(c => c.TestEntityId);
    }
}
