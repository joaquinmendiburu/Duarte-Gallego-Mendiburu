namespace DarkKitchen.Domain.Entities;

public sealed class ProductImage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public int Index { get; set; }
    public string FilePath { get; set; } = string.Empty;
}
