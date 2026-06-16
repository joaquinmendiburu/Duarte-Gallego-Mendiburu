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
        var entity = new TestEntity { Name = "exists" };
        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        var result = _repository.Exist(e => e.Name == "exists");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exist_WhenEntityDoesNotExist_ShouldReturnFalse()
    {
        var result = _repository.Exist(e => e.Name == "does not exist");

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
        _context.Set<TestEntity>().AddRange(entity1, entity2);
        _context.SaveChanges();

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void GetAll_WhenPredicateProvided_ShouldReturnMatchingEntities()
    {
        _context.Set<TestEntity>().AddRange(
            new TestEntity { Name = "test1" },
            new TestEntity { Name = "test2" },
            new TestEntity { Name = "other" });
        _context.SaveChanges();

        var result = _repository.GetAll(e => e.Name.StartsWith("test"));

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public void Get_WhenEntityExists_ShouldReturnEntity()
    {
        var entity = new TestEntity { Name = "test" };
        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        var result = _repository.Get(e => e.Name == "test");

        Assert.IsNotNull(result);
        Assert.AreEqual(entity.Id, result.Id);
    }

    [TestMethod]
    public void Get_WhenEntityDoesNotExist_ShouldThrowException()
    {
        var ex = Assert.ThrowsException<EntityNotFoundException>(
            () => _repository.Get(e => e.Name == "NonExisting"));

        Assert.AreEqual("Entity TestEntity not found", ex.Message);
    }

    [TestMethod]
    public void Update_WhenEntityExists_ShouldPersistChanges()
    {
        var entity = new TestEntity { Name = "original" };
        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        entity.Name = "modified";
        _repository.Update(entity);

        Assert.AreEqual("modified", _context.TestEntities.First().Name);
    }

    [TestMethod]
    public void Delete_WhenEntityExists_ShouldRemoveEntity()
    {
        var entity = new TestEntity { Name = "to delete" };
        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        _repository.Delete(entity);

        Assert.AreEqual(0, _context.TestEntities.Count());
    }

    [TestMethod]
    public void GetAll_WhenIncludesProvided_ShouldReturnEntitiesWithIncludedNavigation()
    {
        var entity = new TestEntity
        {
            Name = "test",
            Child = new TestChildEntity { Value = "child-test" }
        };

        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        var result = _repository.GetAll(null, e => e.Child!);

        Assert.AreEqual(1, result.Count);
        Assert.IsNotNull(result[0].Child);
        Assert.AreEqual("child-test", result[0].Child!.Value);
    }

    [TestMethod]
    public void GetAll_WhenPredicateAndIncludesProvided_ShouldReturnMatchingEntitiesWithIncludedNavigation()
    {
        _context.Set<TestEntity>().AddRange(
            new TestEntity { Name = "test1", Child = new TestChildEntity { Value = "included" } },
            new TestEntity { Name = "other", Child = new TestChildEntity { Value = "not-included" } });
        _context.SaveChanges();

        var result = _repository.GetAll(e => e.Name.StartsWith("test"), e => e.Child!);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("test1", result[0].Name);
        Assert.IsNotNull(result[0].Child);
        Assert.AreEqual("included", result[0].Child!.Value);
    }

    [TestMethod]
    public void Get_WhenIncludesProvided_ShouldReturnEntityWithIncludedNavigation()
    {
        var entity = new TestEntity
        {
            Name = "test",
            Child = new TestChildEntity { Value = "child-test" }
        };

        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        var result = _repository.Get(e => e.Name == "test", e => e.Child!);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Child);
        Assert.AreEqual("child-test", result.Child!.Value);
    }

    [TestMethod]
    public void GetAll_WithThenInclude_ShouldReturnEntitiesWithNestedNavigation()
    {
        var grandChild = new TestGrandChildEntity { Value = "grand-child-value" };
        var child = new TestChildEntity { Value = "child-value", GrandChild = grandChild };
        var entity = new TestEntity
        {
            Name = "test",
            Children = [child],
        };

        _context.Set<TestEntity>().Add(entity);
        _context.SaveChanges();

        var result = _repository.GetAll<TestChildEntity, TestGrandChildEntity>(
            null,
            e => e.Children,
            c => c.GrandChild);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1, result[0].Children.Count);
        Assert.IsNotNull(result[0].Children.First().GrandChild);
        Assert.AreEqual("grand-child-value", result[0].Children.First().GrandChild!.Value);
    }

    [TestMethod]
    public void GetAll_WithPredicateAndThenInclude_ShouldFilterAndReturnEntitiesWithNestedNavigation()
    {
        var grandChild = new TestGrandChildEntity { Value = "grand-child-value" };
        var child = new TestChildEntity { Value = "child-value", GrandChild = grandChild };
        _context.Set<TestEntity>().AddRange(
            new TestEntity { Name = "match", Children = [child] },
            new TestEntity { Name = "other" });
        _context.SaveChanges();

        var result = _repository.GetAll<TestChildEntity, TestGrandChildEntity>(
            e => e.Name == "match",
            e => e.Children,
            c => c.GrandChild);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("match", result[0].Name);
        Assert.AreEqual(1, result[0].Children.Count);
        Assert.IsNotNull(result[0].Children.First().GrandChild);
        Assert.AreEqual("grand-child-value", result[0].Children.First().GrandChild!.Value);
    }
}
