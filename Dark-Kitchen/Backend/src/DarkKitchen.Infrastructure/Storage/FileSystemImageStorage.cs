using System.Diagnostics.CodeAnalysis;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Infrastructure.Storage;

[ExcludeFromCodeCoverage]
public class FileSystemImageStorage(string basePath) : IImageStorage
{
    private readonly string _basePath = basePath;

    public async Task<string> SaveAsync(Guid productId, int index, Stream content)
    {
        var directory = Path.Combine(_basePath, "products", productId.ToString());
        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(directory, $"{index}.jpg");
        using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream);

        return $"storage/products/{productId}/{index}.jpg";
    }

    public async Task<byte[]> GetAsync(string filePath)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        return await File.ReadAllBytesAsync(fullPath);
    }

    public async Task DeleteAllAsync(Guid productId)
    {
        var directory = Path.Combine(_basePath, "products", productId.ToString());
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }

        await Task.CompletedTask;
    }
}
