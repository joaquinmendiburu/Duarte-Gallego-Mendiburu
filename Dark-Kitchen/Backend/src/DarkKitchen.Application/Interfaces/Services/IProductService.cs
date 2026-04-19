using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponse> CreateProductAsync(CreateProductRequest request, IReadOnlyList<Stream> imageStreams);

    Task<byte[]> GetProductImageAsync(Guid productId, int index);
}
