namespace DarkKitchen.Application.DTOs.Product.Request;

public class ImportProductsRequest
{
    public string ImporterName { get; set; } = null!;
    public Stream DataFile { get; set; } = null!;
    public IReadOnlyDictionary<string, Stream> Images { get; set; } = null!;
}
