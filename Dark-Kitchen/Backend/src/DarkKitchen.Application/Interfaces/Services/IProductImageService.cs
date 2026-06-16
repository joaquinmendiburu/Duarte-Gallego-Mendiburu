namespace DarkKitchen.Application.Interfaces.Services;

public interface IProductImageService
{
    Task<byte[]> GetProductImage(Guid imageId);
}
