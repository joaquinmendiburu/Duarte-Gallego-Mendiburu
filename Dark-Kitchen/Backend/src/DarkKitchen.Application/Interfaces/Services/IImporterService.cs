using DarkKitchen.Application.DTOs.Importer.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IImporterService
{
    IEnumerable<ImporterResponse> GetImporters();
}
