namespace DarkKitchen.Infrastructure.Tests.Helpers;

public class TestEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    public Guid? ChildId { get; set; }
    public TestChildEntity? Child { get; set; }
    public ICollection<TestChildEntity> Children { get; set; } = [];
}
