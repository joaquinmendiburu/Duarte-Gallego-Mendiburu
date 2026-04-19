using AutoMapper;
using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.DTOs.Product.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Products;

public class ProductService(
    IRepository<Product> productRepository,
    IMapper mapper,
    IProductValidator validator) : IProductService
{
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IProductValidator _validator = validator;

    public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request, IReadOnlyList<string> imagePaths)
    {
        _validator.ValidateForCreation(request);

        if (imagePaths.Count == 0)
        {
            throw new ValidationException("images", "Se requiere al menos una imagen");
        }

        if (imagePaths.Any(string.IsNullOrWhiteSpace))
        {
            throw new ValidationException("images", "Los paths de las imágenes no pueden ser nulos o vacíos");
        }

        if (_productRepository.Exist(p => p.Code == request.Code))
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
            IsActive = request.IsActive,
            Images = imagePaths.Select((path, i) => new ProductImage
            {
                Index = i + 1,
                FilePath = path
            }).ToList()
        };

        var added = _productRepository.Add(product);

        return await Task.FromResult(_mapper.Map<ProductResponse>(added));
    }
}
