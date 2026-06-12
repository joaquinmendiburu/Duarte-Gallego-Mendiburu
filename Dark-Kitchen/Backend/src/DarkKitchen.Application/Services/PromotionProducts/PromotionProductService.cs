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
    public Task<PromotionProductResponse> AssociateAsync(CreatePromotionProductRequest request)
    {
        var promotion = promotionRepository.Get(p => p.Id == request.PromotionId);
        var product = productRepository.Get(p => p.Id == request.ProductId);

        if(promotionProductRepository.Exist(pp => pp.PromotionId == promotion.Id && pp.ProductId == product.Id))
        {
            throw new EntityAlreadyAssociatedException(product.Code);
        }

        var promotionProduct = new PromotionProduct(request.PromotionId, request.ProductId);
        var added = promotionProductRepository.Add(promotionProduct);

        return Task.FromResult(mapper.Map<PromotionProductResponse>(added));
    }

    public Task DisassociateAsync(Guid id)
    {
        var promotionProduct = promotionProductRepository
            .GetAll(pp => pp.Id == id)
            .FirstOrDefault() ?? throw new RelationNotFoundException("Promotion, product, or association between them was not found");

        promotionProductRepository.Delete(promotionProduct);

        return Task.CompletedTask;
    }
}
