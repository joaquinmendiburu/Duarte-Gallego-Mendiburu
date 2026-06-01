using System.Reflection;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using DarkKitchen.Plugins.Contracts;
using DarkKitchen.Shared;

namespace DarkKitchen.Plugins.Runtime.Importers;

public class ProductImporterManager(string pluginsPath) : IProductImporterLoader, IProductImporterExecutor
{
    private readonly string _pluginsPath = pluginsPath;

    public IEnumerable<Importer> GetImporters()
    {
        var importers = new List<Importer>();

        foreach (var dll in Directory.GetFiles(_pluginsPath, "*.dll"))
        {
            Assembly assembly = Assembly.LoadFile(dll);
            var implementationTypes = GetImplementationsTypes<IProductImporter>(assembly);
            foreach (var type in implementationTypes)
            {
                if (Activator.CreateInstance(type) is IProductImporter importer)
                {
                    importers.Add(new Importer(Path.GetFileName(dll), importer.Name, importer.Description));
                }
            }
        }

        return importers;
    }

    private List<Type> GetImplementationsTypes<TInterface>(Assembly assembly)
    {
        var types = assembly
            .GetTypes()
            .Where(t => t.IsClass && typeof(TInterface).IsAssignableFrom(t) && !t.IsAbstract)
            .ToList();

        return types;
    }

    public async Task<IEnumerable<ImportedProductData>> ExecuteImportsAsync(
        string importerName, Stream dataFile, IEnumerable<Stream> imageStreams)
    {
        IEnumerable<ImportedProductData> result = Enumerable.Empty<ImportedProductData>();
        var dllPath = Path.Combine(_pluginsPath, Path.GetFileName(importerName));

        if (!File.Exists(dllPath))
        {
            throw new EntityNotFoundException($"Importer '{importerName}' was not found");
        }

        Assembly assembly = Assembly.LoadFile(dllPath);
        var types = GetImplementationsTypes<IProductImporter>(assembly);

        if (!types.Any())
        {
            throw new EntityNotFoundException($"No valid importer found in '{importerName}'");
        }

        if(Activator.CreateInstance(types[0]) is IProductImporter importer)
        {
            result = await importer.ImportProductsAsync(dataFile, imageStreams);
        }

        return result;
    }
}
