namespace DarkKitchen.Infrastructure.Tests.Helpers;

public class TestChildEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Value { get; set; } = string.Empty;
    public Guid? TestEntityId { get; set; }
    public Guid? GrandChildId { get; set; }
    public TestGrandChildEntity GrandChild { get; set; } = null!;
}
