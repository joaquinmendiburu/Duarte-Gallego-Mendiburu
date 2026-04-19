namespace DarkKitchen.Domain.Interfaces;

public interface IImageStorage
{
    Task<string> SaveAsync(Guid productId, int index, Stream content);
    Task<byte[]> GetAsync(string filePath);
    Task DeleteAllAsync(Guid productId);
}
