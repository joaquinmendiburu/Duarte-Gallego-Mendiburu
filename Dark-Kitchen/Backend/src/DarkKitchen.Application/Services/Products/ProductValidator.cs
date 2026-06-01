using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Shared;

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

    public void ValidateForImport(ImportedProductData data, IReadOnlyDictionary<string, Stream> images)
    {
        ValidateRequiredFieldsForImport(data);
        ValidateLengthsForImport(data);
        ValidateFormatsForImport(data);
        ValidatePrice(data.Price);
        ValidateImagesForImport(data);
        ValidateImagesExistence(data, images);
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
        ValidateRegex(request.Code, "code", "^[a-zA-Z0-9]+$", "Code can only contain letters and numbers");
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
        ValidateRegex(request.Code, "code", "^[a-zA-Z0-9]+$", "Code can only contain letters and numbers");
    }

    private static void ValidatePrice(decimal price)
    {
        if(price <= 0)
        {
            throw new ValidationException("price", "Price must be greater than 0");
        }
    }

    private void ValidateRequiredFieldsForImport(ImportedProductData data)
    {
        ValidateNullOrEmpty(data.Code, "code");
        ValidateNullOrEmpty(data.Name, "name");
        ValidateNullOrEmpty(data.Description, "description");
        ValidateNullOrEmpty(data.ProductLine, "productLine");
        ValidateNullOrEmpty(data.Category, "category");
    }

    private void ValidateLengthsForImport(ImportedProductData data)
    {
        ValidateLength(data.Code, "code", 5, 20);
        ValidateLength(data.Name, "name", 10, 50);
        ValidateLength(data.Description, "description", 20, 500);
    }

    private void ValidateFormatsForImport(ImportedProductData data)
    {
        ValidateRegex(data.Code, "code", "^[a-zA-Z0-9]+$", "Code can only contain letters and numbers");
    }

    private static void ValidateImagesForImport(ImportedProductData data)
    {
        if(!data.ImageFileNames.Any())
        {
            throw new ValidationException("images", "At least one image is required");
        }

        if(data.ImageFileNames.Count() > 3)
        {
            throw new ValidationException("images", "A product cannot have more than 3 images");
        }
    }

    private static void ValidateImagesExistence(ImportedProductData data, IReadOnlyDictionary<string, Stream> images)
    {
        foreach(var fileName in data.ImageFileNames)
        {
            if(!images.ContainsKey(fileName))
            {
                throw new ValidationException("images", $"Image file '{fileName}' was not found in the uploaded files");
            }
        }
    }
}
