using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Infrastructure.Storage;

public class FileSystemImageStorage(string basePath) : IImageStorage
{
    private readonly string _basePath = basePath;

    public async Task<string> Save(Guid productId, int index, Stream content)
    {
        var directory = Path.Combine(_basePath, "products", productId.ToString());
        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(directory, $"{index}.jpg");
        await using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream);

        return $"products/{productId}/{index}.jpg";
    }

    public async Task<byte[]> Get(string filePath)
    {
        var fullPath = Path.Combine(_basePath, filePath);

        try
        {
            return await File.ReadAllBytesAsync(fullPath);
        }
        catch (FileNotFoundException)
        {
            throw new EntityNotFoundException("ProductImage", filePath);
        }
        catch (DirectoryNotFoundException)
        {
            throw new EntityNotFoundException("ProductImage", filePath);
        }
    }

    public async Task DeleteAll(Guid productId)
    {
        var directory = Path.Combine(_basePath, "products", productId.ToString());

        if(Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }

        await Task.CompletedTask;
    }
}
