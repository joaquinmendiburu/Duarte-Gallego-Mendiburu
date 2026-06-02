namespace DarkKitchen.Shared;

public record ImportedProductData(
    string Code,
    string Name,
    string Description,
    string ProductLine,
    string Category,
    decimal Price
)
{
    public IEnumerable<string> ImageFileNames { get; init; } = [];
}
