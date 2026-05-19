using DarkKitchen.Application.DTOs.Importer.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Importers;

public class ImporterService(IProductImporterLoader loader) : IImporterService
{
    private readonly IProductImporterLoader _loader = loader;

    public IEnumerable<ImporterResponse> GetImporters()
    {
        var loader = _loader;
        throw new NotImplementedException();
    }
}
