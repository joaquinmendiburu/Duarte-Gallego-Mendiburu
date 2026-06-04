using DarkKitchen.Domain.ValueObjects;

namespace DarkKitchen.Domain.Interfaces;

public interface IProductImporterLoader
{
    IEnumerable<Importer> GetImporters();
}
