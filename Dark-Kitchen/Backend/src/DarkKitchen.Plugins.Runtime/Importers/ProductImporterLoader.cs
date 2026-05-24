using System.Reflection;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;
using DarkKitchen.Plugins.Contracts;

namespace DarkKitchen.Plugins.Runtime.Importers;

public class ProductImporterLoader(string pluginsPath) : IProductImporterLoader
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
}
