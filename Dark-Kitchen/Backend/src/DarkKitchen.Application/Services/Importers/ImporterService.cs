using DarkKitchen.Application.DTOs.Importer.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Importers;

public class ImporterService(IProductImporterLoader loader) : IImporterService
{
    private readonly IProductImporterLoader _loader = loader;

    public IEnumerable<ImporterResponse> GetImporters()
    {
        return _loader.GetImporters().Select(importer => new ImporterResponse
        {
            DllName = importer.DllName,
            Name = importer.Name,
            Description = importer.Description
        });
    }
}
