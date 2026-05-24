namespace DarkKitchen.Application.DTOs.Product.Request;

public class ImportProductsRequest
{
    public string ImporterName { get; set; } = null!;
    public Stream DataFile { get; set; } = null!;
    public IEnumerable<Stream> Images { get; set; } = null!;
}
