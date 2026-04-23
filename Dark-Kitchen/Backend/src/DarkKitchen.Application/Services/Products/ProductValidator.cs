using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Services.Products;

public sealed class ProductValidator : ValidatorBase, IProductValidator
{
    public void ValidateForCreation(CreateProductRequest request)
    {
        ValidateRequiredFields(request);
        ValidateLengths(request);
        ValidateFormats(request);
        ValidatePrice(request.Price);
    }

    public void ValidateForUpdate(UpdateProductRequest request)
    {
        ValidateRequiredFieldsForUpdate(request);
        ValidateLengthsForUpdate(request);
        ValidateFormatsForUpdate(request);
        ValidatePrice(request.Price);
    }

    private void ValidateRequiredFieldsForUpdate(UpdateProductRequest request)
    {
        ValidateNullOrEmpty(request.Code, "code");
        ValidateNullOrEmpty(request.Name, "name");
        ValidateNullOrEmpty(request.Description, "description");
        ValidateNullOrEmpty(request.ProductLine, "productLine");
        ValidateNullOrEmpty(request.Category, "category");
    }

    private void ValidateLengthsForUpdate(UpdateProductRequest request)
    {
        ValidateLength(request.Code, "code", 5, 20);
        ValidateLength(request.Name, "name", 10, 50);
        ValidateLength(request.Description, "description", 20, 500);
    }

    private void ValidateFormatsForUpdate(UpdateProductRequest request)
    {
        ValidateRegex(request.Code, "code", "^[a-zA-Z0-9]+$", "El campo code solo puede contener letras y números");
    }

    private void ValidateRequiredFields(CreateProductRequest request)
    {
        ValidateNullOrEmpty(request.Code, "code");
        ValidateNullOrEmpty(request.Name, "name");
        ValidateNullOrEmpty(request.Description, "description");
        ValidateNullOrEmpty(request.ProductLine, "productLine");
        ValidateNullOrEmpty(request.Category, "category");
    }

    private void ValidateLengths(CreateProductRequest request)
    {
        ValidateLength(request.Code, "code", 5, 20);
        ValidateLength(request.Name, "name", 10, 50);
        ValidateLength(request.Description, "description", 20, 500);
    }

    private void ValidateFormats(CreateProductRequest request)
    {
        ValidateRegex(request.Code, "code", "^[a-zA-Z0-9]+$", "El campo code solo puede contener letras y números");
    }

    private static void ValidatePrice(decimal price)
    {
        if(price <= 0)
        {
            throw new ValidationException("price", "El campo price debe ser mayor a 0");
        }
    }
}
