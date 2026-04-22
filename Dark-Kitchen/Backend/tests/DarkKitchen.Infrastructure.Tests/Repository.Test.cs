using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Infrastructure.Repositories;
using DarkKitchen.Infrastructure.Tests.Helpers;

namespace DarkKitchen.Infrastructure.Tests;

[TestClass]
public class RepositoryTests
{
    private readonly TestDbContext _context = DbContextBuilder.BuildTestDbContext();
    private readonly Repository<TestEntity> _repository;

    public RepositoryTests()
    {
        _repository = new Repository<TestEntity>(_context);
    }

    [TestInitialize]
    public void Setup()
    {
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Exist_WhenEntityExists_ShouldReturnTrue()
    {
        var entity = new TestEntity { Name = "existe" };
        _repository.Add(entity);

        var result = _repository.Exist(e => e.Name == "existe");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exist_WhenEntityDoesNotExist_ShouldReturnFalse()
    {
        var result = _repository.Exist(e => e.Name == "no existe");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Add_WhenEntityIsValid_ShouldPersistAndReturnEntity()
    {
        var entity = new TestEntity { Name = "test" };

        var result = _repository.Add(entity);

        Assert.IsNotNull(result);
        Assert.AreEqual(entity.Id, result.Id);
        Assert.AreEqual(1, _context.TestEntities.Count());
    }

    [TestMethod]
    public void GetAll_WhenCalled_ShouldReturnAllEntities()
    {
        var entity1 = new TestEntity { Name = "test1" };
        var entity2 = new TestEntity { Name = "test2" };
        _repository.Add(entity1);
        _repository.Add(entity2);

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void GetAll_WhenPredicateProvided_ShouldReturnMatchingEntities()
    {
        _repository.Add(new TestEntity { Name = "test1" });
        _repository.Add(new TestEntity { Name = "test2" });
        _repository.Add(new TestEntity { Name = "other" });

        var result = _repository.GetAll(e => e.Name.StartsWith("test"));

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void Get_WhenEntityExists_ShouldReturnEntity()
    {
        var entity = new TestEntity { Name = "test" };
        _repository.Add(entity);

        var result = _repository.Get(e => e.Name == "test");

        Assert.IsNotNull(result);
        Assert.AreEqual(entity.Id, result.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(EntityNotFoundException))]
    public void Get_WhenEntityDoesNotExist_ShouldThrowException()
    {
        _repository.Get(e => e.Name == "NonExisting");
    }

    [TestMethod]
    public void Update_WhenEntityExists_ShouldPersistChanges()
    {
        var entity = new TestEntity { Name = "original" };
        _repository.Add(entity);

        entity.Name = "modificado";
        _repository.Update(entity);

        Assert.AreEqual("modificado", _context.TestEntities.First().Name);
    }

    [TestMethod]
    public void Delete_WhenEntityExists_ShouldRemoveEntity()
    {
        var entity = new TestEntity { Name = "to delete" };
        _repository.Add(entity);

        _repository.Delete(entity);

        Assert.AreEqual(0, _context.TestEntities.Count());
    }
}
