namespace DarkKitchen.Application.DTOs.Importer.Response;

public sealed record ImporterResponse
{
    public string DllName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
