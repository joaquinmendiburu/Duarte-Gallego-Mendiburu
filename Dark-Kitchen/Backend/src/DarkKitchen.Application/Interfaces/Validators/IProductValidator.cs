using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Shared;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IProductValidator
{
    void ValidateForCreation(CreateProductRequest request);
    void ValidateForUpdate(UpdateProductRequest request);
    void ValidateForImport(ImportedProductData data, IReadOnlyDictionary<string, Stream> images);
}
