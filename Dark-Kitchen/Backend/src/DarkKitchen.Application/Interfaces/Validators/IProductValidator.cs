using DarkKitchen.Application.DTOs.Product.Request;

namespace DarkKitchen.Application.Interfaces.Validators;

public interface IProductValidator
{
    void ValidateForCreation(CreateProductRequest request);

    void ValidateForUpdate(UpdateProductRequest request);
}
