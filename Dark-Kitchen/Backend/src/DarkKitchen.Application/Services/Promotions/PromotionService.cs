using AutoMapper;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Promotions;

public class PromotionService(
    IRepository<Promotion> promotionRepository,
    IRepository<Product> productRepository,
    IMapper mapper,
    IPromotionValidator validator
) : IPromotionService
{
    private readonly IRepository<Promotion> _promotionRepository = promotionRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IPromotionValidator _validator = validator;

    public async Task<PromotionResponse> CreatePromotion(CreatePromotionRequest request)
    {
        _validator.ValidateForCreation(request);

        var promotion = new Promotion
        {
            Name = request.Name,
            ValidFrom = DateOnly.ParseExact(request.ValidFrom, "yyyy-MM-dd", null),
            ValidTo = DateOnly.ParseExact(request.ValidTo, "yyyy-MM-dd", null),
            DiscountPercentage = request.DiscountPercentage,
        };

        var addedPromotion = _promotionRepository.Add(promotion);
        return await Task.FromResult(_mapper.Map<PromotionResponse>(addedPromotion));
    }

    public async Task<PromotionResponse> UpdatePromotion(Guid id, UpdatePromotionRequest request)
    {
        _validator.ValidateForUpdate(request);

        var promotion = _promotionRepository.Get(p => p.Id == id);

        promotion.Name = request.Name;
        promotion.ValidFrom = DateOnly.ParseExact(request.ValidFrom, "yyyy-MM-dd", null);
        promotion.ValidTo = DateOnly.ParseExact(request.ValidTo, "yyyy-MM-dd", null);
        promotion.DiscountPercentage = request.DiscountPercentage;

        _promotionRepository.Update(promotion);
        return await Task.FromResult(_mapper.Map<PromotionResponse>(promotion));
    }

    public Task<List<PromotionResponse>> GetPromotions(GetPromotionsRequest request, bool isAdmin)
    {
        var includeAll = isAdmin && request.IncludeAll;
        var effectiveDate = includeAll
            ? DateOnly.MinValue
            : ParseEffectiveDate(request.Date);
        var promotions = _promotionRepository.GetAll(
            p => (includeAll || (effectiveDate >= p.ValidFrom && effectiveDate <= p.ValidTo))
                && (
                    (string.IsNullOrEmpty(request.ProductLine) && string.IsNullOrEmpty(request.ProductCode))
                    || p.Products.Any(prod =>
                        (string.IsNullOrEmpty(request.ProductLine) || prod.ProductLine == request.ProductLine)
                        && (string.IsNullOrEmpty(request.ProductCode) || prod.Code == request.ProductCode))
                ),
            p => p.Products);
        return Task.FromResult(promotions.Select(_mapper.Map<PromotionResponse>).ToList());
    }

    public Task<PromotionWithProductsResponse> AssociateProduct(Guid promotionId, AssociateProductRequest request)
    {
        var promotion = _promotionRepository.Get(p => p.Id == promotionId, p => p.Products);
        var product = _productRepository.Get(p => p.Id == request.ProductId);

        if(promotion.Products.Any(p => p.Id == product.Id))
        {
            throw new EntityAlreadyAssociatedException(product.Code);
        }

        promotion.Products.Add(product);
        _promotionRepository.Update(promotion);

        return Task.FromResult(_mapper.Map<PromotionWithProductsResponse>(promotion));
    }

    public Task DisassociateProduct(Guid promotionId, Guid productId)
    {
        Promotion promotion;
        try
        {
            promotion = _promotionRepository.Get(p => p.Id == promotionId, p => p.Products);
        }
        catch(EntityNotFoundException)
        {
            throw new RelationNotFoundException("Promotion, product, or association between them was not found");
        }

        var product = promotion.Products.FirstOrDefault(p => p.Id == productId)
            ?? throw new RelationNotFoundException("Promotion, product, or association between them was not found");

        promotion.Products.Remove(product);
        _promotionRepository.Update(promotion);

        return Task.CompletedTask;
    }

    private static DateOnly ParseEffectiveDate(string? date)
    {
        if(string.IsNullOrEmpty(date))
        {
            return DateOnly.FromDateTime(DateTime.Today);
        }

        if(
            !DateOnly.TryParseExact(
                date,
                "yyyy-MM-dd",
                null,
                System.Globalization.DateTimeStyles.None,
                out var parsed)
        )
        {
            throw new ValidationException("date", "El campo date debe tener el formato yyyy-MM-dd");
        }

        return parsed;
    }
}
