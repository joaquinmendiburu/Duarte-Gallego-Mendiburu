using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Infrastructure.Importers;

public class ProductImporterLoader(string pluginsPath) : IProductImporterLoader
{
    private readonly string _pluginsPath = pluginsPath;

    public IEnumerable<Importer> GetImporters()
    {
        var importers = new List<Importer>();
        var pluginsPath = _pluginsPath;

        return importers;
    }
}
