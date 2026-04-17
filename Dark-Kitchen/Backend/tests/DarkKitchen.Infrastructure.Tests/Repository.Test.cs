using DarkKitchen.Infrastructure.Repositories;
using DarkKitchen.Infrastructure.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.Infrastructure.Tests;

[TestClass]
public class RepositoryTests
{
    private TestDbContext _context = null!;
    private Repository<TestEntity> _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new TestDbContext(options);
        _repository = new Repository<TestEntity>(_context);
    }

    [TestCleanup]
    public void Cleanup() => _context.Dispose();

    [TestMethod]
    public void Exist_WhenEntityExists_ShouldReturnTrue()
    {
        var entity = new TestEntity { Name = "existe" };
        _repository.Add(entity);

        var result = _repository.Exist(e => e.Name == "existe");

        Assert.IsTrue(result);
    }
}