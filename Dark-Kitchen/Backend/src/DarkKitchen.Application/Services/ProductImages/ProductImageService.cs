using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.ProductImages;

public class ProductImageService(
    IRepository<ProductImage> productImageRepository,
    IImageStorage imageStorage) : IProductImageService
{
    private readonly IRepository<ProductImage> _productImageRepository = productImageRepository;
    private readonly IImageStorage _imageStorage = imageStorage;

    public async Task<byte[]> GetProductImage(Guid imageId)
    {
        var image = _productImageRepository
            .GetAll(i => i.Id == imageId)
            .FirstOrDefault();

        if(image == null)
        {
            throw new EntityNotFoundException("ProductImage", imageId.ToString());
        }

        return await _imageStorage.Get(image.FilePath);
    }
}
