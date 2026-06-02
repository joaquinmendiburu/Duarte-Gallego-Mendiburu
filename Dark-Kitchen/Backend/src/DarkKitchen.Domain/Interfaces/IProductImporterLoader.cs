using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Domain.Interfaces;

public interface IProductImporterLoader
{
    IEnumerable<Importer> GetImporters();
}
