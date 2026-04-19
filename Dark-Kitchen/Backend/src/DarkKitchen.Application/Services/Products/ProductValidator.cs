using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Validators;

namespace DarkKitchen.Application.Services.Products;

public sealed class ProductValidator : ValidatorBase, IProductValidator
{
    public void ValidateForCreation(CreateProductRequest request)
    {
        ValidateNullOrEmpty(request.Code, "code");
        ValidateLength(request.Code, "code", 5, 20);
        ValidateRegex(request.Code, "code", "^[a-zA-Z0-9]+$", "El campo code solo puede contener letras y números");
        ValidateNullOrEmpty(request.Name, "name");
        ValidateLength(request.Name, "name", 10, 50);
        ValidateNullOrEmpty(request.Description, "description");
        ValidateLength(request.Description, "description", 20, 500);
        ValidateNullOrEmpty(request.ProductLine, "productLine");
        ValidateNullOrEmpty(request.Category, "category");
    }
}
