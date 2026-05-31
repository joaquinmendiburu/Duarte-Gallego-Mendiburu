using DarkKitchen.Shared;

namespace DarkKitchen.Plugins.Contracts;

public interface IProductImporter
{
    string Name { get; }
    string Description { get; }
    Task<IEnumerable<ImportedProductData>> ImportProductsAsync(Stream dataFile, IEnumerable<Stream> images);
}
