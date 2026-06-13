using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using DarkKitchen.Shared;

namespace DarkKitchen.Application.Services.Products;

public class ProductService(
    IRepository<Product> productRepository,
    IRepository<ProductImage> productImageRepository,
    IMapper mapper,
    IProductValidator validator,
    IImageStorage imageStorage,
    IProductImporterExecutor importerExecutor,
    IAuditLogService auditLogService) : IProductService
{
    public async Task<ProductResponse> CreateProduct(CreateProductRequest request, IReadOnlyList<Stream> imageStreams, User currentUser)
    {
        validator.ValidateForCreation(request);

        if(imageStreams.Count == 0)
        {
            throw new ValidationException("images", "At least one image is required");
        }

        if(imageStreams.Count > 3)
        {
            throw new ValidationException("images", "A maximum of 3 images are allowed");
        }

        if(imageStreams.Any(s => s == null))
        {
            throw new ValidationException("images", "Image streams cannot be null");
        }

        if(productRepository.Exist(p => p.Code == request.Code))
        {
            throw new EntityAlreadyExistsException("Product", $"Code '{request.Code}'");
        }

        var product = new Product
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            ProductLine = request.ProductLine,
            Category = request.Category,
            Price = request.Price,
            IsActive = request.IsActive
        };

        var images = new List<ProductImage>();

        for(var i = 0; i < imageStreams.Count; i++)
        {
            var path = await imageStorage.Save(product.Id, i + 1, imageStreams[i]);
            images.Add(new ProductImage { ProductId = product.Id, Index = i + 1, FilePath = path });
        }

        product.Images = images;

        var added = productRepository.Add(product);

        auditLogService.Log(
            AuditedEntity.Product,
            added.Id,
            AuditAction.Create,
            BuildCreateDescription(added),
            currentUser);

        return mapper.Map<ProductResponse>(added);
    }

    public Task<List<ProductResponse>> GetProducts(GetProductsRequest request)
    {
        var products = productRepository.GetAll(BuildProductsFilter(request), p => p.Images);
        return Task.FromResult(products.Select(mapper.Map<ProductResponse>).ToList());
    }

    private static Expression<Func<Product, bool>> BuildProductsFilter(GetProductsRequest request) => p =>
        (request.ProductLine == null || p.ProductLine == request.ProductLine) &&
        (request.Name == null || p.Name.Contains(request.Name)) &&
        (request.Category == null || request.Category.Length == 0 || request.Category.Contains(p.Category)) &&
        (request.IsActive == null || p.IsActive == request.IsActive) &&
        (request.Code == null || p.Code == request.Code);

    public async Task<ProductResponse> UpdateProduct(Guid id, UpdateProductRequest request,
        IReadOnlyList<Stream>? imageStreams, User currentUser)
    {
        validator.ValidateForUpdate(request);

        var product = productRepository.Get(p => p.Id == id);

        if(productRepository.Exist(p => p.Code == request.Code && p.Id != id))
        {
            throw new EntityAlreadyExistsException("Product", $"Code '{request.Code}'");
        }

        var snapshot = new Product
        {
            Id = product.Id,
            Code = product.Code,
            Name = product.Name,
            Description = product.Description,
            ProductLine = product.ProductLine,
            Category = product.Category,
            Price = product.Price,
            IsActive = product.IsActive,
        };

        product.Code = request.Code;
        product.Name = request.Name;
        product.Description = request.Description;
        product.ProductLine = request.ProductLine;
        product.Category = request.Category;
        product.Price = request.Price;
        product.IsActive = request.IsActive;

        var imagesReplaced = imageStreams != null && imageStreams.Count > 0;
        if(imagesReplaced)
        {
            if(imageStreams!.Count > 3)
            {
                throw new ValidationException("images", "A maximum of 3 images are allowed");
            }

            await ReplaceImages(id, imageStreams);
        }

        productRepository.Update(product);

        auditLogService.Log(
            AuditedEntity.Product,
            product.Id,
            AuditAction.Update,
            BuildUpdateDescription(snapshot, product, imagesReplaced),
            currentUser);

        return mapper.Map<ProductResponse>(product);
    }

    public async Task<IEnumerable<ProductResponse>> ImportProductsAsync(ImportProductsRequest request, User currentUser)
    {
        ValidateImportRequest(request);

        IEnumerable<ImportedProductData> imports =
            await importerExecutor.ExecuteImportsAsync(request.ImporterName, request.DataFile);

        ValidateImports(imports, request.Images);

        return await PersistImports(imports, request.Images, currentUser);
    }

    public void ValidateImportRequest(ImportProductsRequest request)
    {
        if(string.IsNullOrEmpty(request.ImporterName))
        {
            throw new InvalidRequestException("Importer name cannot be empty");
        }

        if(request.DataFile is null)
        {
            throw new InvalidRequestException("Data file cannot be null");
        }
    }

    public void ValidateImports(IEnumerable<ImportedProductData> imports, IReadOnlyDictionary<string, Stream> images)
    {
        foreach(ImportedProductData import in imports)
        {
            validator.ValidateForImport(import, images);

            if(productRepository.Exist(p => p.Code == import.Code))
            {
                throw new EntityAlreadyExistsException("Product", $"Code '{import.Code}'");
            }
        }
    }

    public async Task<List<ProductResponse>> PersistImports(IEnumerable<ImportedProductData> imports, IReadOnlyDictionary<string, Stream> images, User currentUser)
    {
        List<ProductResponse> result = [];

        foreach(ImportedProductData import in imports)
        {
            Product productToAdd = new()
            {
                Code = import.Code,
                Name = import.Name,
                Description = import.Description,
                ProductLine = import.ProductLine,
                Category = import.Category,
                Price = import.Price,
                IsActive = true
            };

            var productImages = new List<ProductImage>();
            var fileNames = import.ImageFileNames.ToList();

            for(var i = 0; i < fileNames.Count; i++)
            {
                var path = await imageStorage.Save(productToAdd.Id, i + 1, images[fileNames[i]]);
                productImages.Add(new ProductImage { ProductId = productToAdd.Id, Index = i + 1, FilePath = path });
            }

            productToAdd.Images = productImages;
            var added = productRepository.Add(productToAdd);

            auditLogService.Log(
                AuditedEntity.Product,
                added.Id,
                AuditAction.Create,
                BuildCreateDescription(added),
                currentUser);

            result.Add(mapper.Map<ProductResponse>(added));
        }

        return result;
    }

    private async Task ReplaceImages(Guid productId, IReadOnlyList<Stream> imageStreams)
    {
        await imageStorage.DeleteAll(productId);

        var existingImages = productImageRepository.GetAll(pi => pi.ProductId == productId);
        foreach(var image in existingImages)
        {
            productImageRepository.Delete(image);
        }

        for(var i = 0; i < imageStreams.Count; i++)
        {
            var path = await imageStorage.Save(productId, i + 1, imageStreams[i]);
            productImageRepository.Add(new ProductImage { ProductId = productId, Index = i + 1, FilePath = path });
        }
    }

    private static string BuildCreateDescription(Product product)
    {
        return $"Product created. Code: '{product.Code}', Name: '{product.Name}'.";
    }

    private static string BuildUpdateDescription(Product before, Product after, bool imagesReplaced)
    {
        var changes = new List<string>();

        if(before.Code != after.Code)
        {
            changes.Add($"Code: '{before.Code}' -> '{after.Code}'");
        }

        if(before.Name != after.Name)
        {
            changes.Add($"Name: '{before.Name}' -> '{after.Name}'");
        }

        if(before.Description != after.Description)
        {
            changes.Add($"Description: '{before.Description}' -> '{after.Description}'");
        }

        if(before.ProductLine != after.ProductLine)
        {
            changes.Add($"ProductLine: '{before.ProductLine}' -> '{after.ProductLine}'");
        }

        if(before.Category != after.Category)
        {
            changes.Add($"Category: '{before.Category}' -> '{after.Category}'");
        }

        if(before.Price != after.Price)
        {
            changes.Add($"Price: {before.Price} -> {after.Price}");
        }

        if(before.IsActive != after.IsActive)
        {
            changes.Add($"IsActive: {before.IsActive} -> {after.IsActive}");
        }

        if(imagesReplaced)
        {
            changes.Add("Images: replaced");
        }

        return changes.Count == 0
            ? "Product updated. No field changes detected."
            : $"Product updated. {string.Join("; ", changes)}.";
    }
}
