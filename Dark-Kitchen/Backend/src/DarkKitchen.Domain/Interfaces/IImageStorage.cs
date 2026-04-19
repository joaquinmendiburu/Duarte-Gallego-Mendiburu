namespace DarkKitchen.Domain.Interfaces;

public interface IImageStorage
{
    Task<string> Save(Guid productId, int index, Stream content);
    Task<byte[]> Get(string filePath);
    Task DeleteAll(Guid productId);
}
