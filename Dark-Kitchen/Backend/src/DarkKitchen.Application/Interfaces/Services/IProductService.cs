using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponse> CreateProduct(CreateProductRequest request, IReadOnlyList<Stream> imageStreams);

    Task<byte[]> GetProductImage(Guid productId, int index);

    Task<List<ProductResponse>> GetProducts(GetProductsRequest request);

    Task<ProductResponse> UpdateProduct(Guid id, UpdateProductRequest request, IReadOnlyList<Stream>? imageStreams);

    Task<IEnumerable<ProductResponse>> ImportProductsAsync(ImportProductsRequest request);
}
