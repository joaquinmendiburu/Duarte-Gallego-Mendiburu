using AutoMapper;
using DarkKitchen.Application.DTOs.PromotionProduct.Request;
using DarkKitchen.Application.DTOs.PromotionProduct.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.PromotionProducts;

public class PromotionProductService(
    IRepository<PromotionProduct> promotionProductRepository,
    IRepository<Promotion> promotionRepository,
    IRepository<Product> productRepository,
    IMapper mapper) : IPromotionProductService
{
    private readonly IRepository<PromotionProduct> _promotionProductRepository = promotionProductRepository;
    private readonly IRepository<Promotion> _promotionRepository = promotionRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IMapper _mapper = mapper;

    public Task<PromotionProductResponse> AssociateAsync(CreatePromotionProductRequest request)
    {
        var promotion = _promotionRepository.Get(p => p.Id == request.PromotionId);
        var product = _productRepository.Get(p => p.Id == request.ProductId);

        if (_promotionProductRepository.Exist(pp => pp.PromotionId == promotion.Id && pp.ProductId == product.Id))
        {
            throw new EntityAlreadyAssociatedException(product.Code);
        }

        var promotionProduct = new PromotionProduct(request.PromotionId, request.ProductId);
        var added = _promotionProductRepository.Add(promotionProduct);

        return Task.FromResult(_mapper.Map<PromotionProductResponse>(added));
    }

    public Task DisassociateAsync(Guid id)
    {
        var promotionProduct = _promotionProductRepository
            .GetAll(pp => pp.Id == id)
            .FirstOrDefault() ?? throw new RelationNotFoundException("Promotion, product, or association between them was not found");

        _promotionProductRepository.Delete(promotionProduct);

        return Task.CompletedTask;
    }
}
