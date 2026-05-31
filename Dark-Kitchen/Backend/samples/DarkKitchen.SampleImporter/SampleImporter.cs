using System.Text.Json;
using DarkKitchen.Plugins.Contracts;
using DarkKitchen.Shared;

namespace DarkKitchen.Samples;

public sealed class SampleImporter : IProductImporter
{
    public string Name => "Sample Importer";
    public string Description => "Imports products from a JSON file";

    public async Task<IEnumerable<ImportedProductData>> ImportProductsAsync(Stream dataFile, IEnumerable<Stream> images)
    {
        var result = await JsonSerializer.DeserializeAsync<List<ImportedProductData>>(dataFile);
        return result ?? [];
    }
}
