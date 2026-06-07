using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponse> CreateProduct(CreateProductRequest request, IReadOnlyList<Stream> imageStreams, User currentUser);

    Task<List<ProductResponse>> GetProducts(GetProductsRequest request);

    Task<ProductResponse> UpdateProduct(Guid id, UpdateProductRequest request, IReadOnlyList<Stream>? imageStreams, User currentUser);

    Task<IEnumerable<ProductResponse>> ImportProductsAsync(ImportProductsRequest request, User currentUser);
}
