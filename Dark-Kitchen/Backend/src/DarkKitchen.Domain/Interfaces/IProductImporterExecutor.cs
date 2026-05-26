using DarkKitchen.Shared;

namespace DarkKitchen.Domain.Interfaces;

public interface IProductImporterExecutor
{
    public Task<IEnumerable<ImportedProductData>> ExecuteImportsAsync(string importerName, Stream dataFile,
        IEnumerable<Stream> imageStreams);
}
