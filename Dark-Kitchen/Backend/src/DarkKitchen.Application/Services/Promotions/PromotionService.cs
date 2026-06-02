using AutoMapper;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Promotions;

public class PromotionService(
    IRepository<Promotion> promotionRepository,
    IRepository<Product> productRepository,
    IMapper mapper,
    IPromotionValidator validator,
    IAuditLogService auditLogService
) : IPromotionService
{
    private readonly IRepository<Promotion> _promotionRepository = promotionRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IPromotionValidator _validator = validator;
    private readonly IAuditLogService _auditLogService = auditLogService;

    public async Task<PromotionResponse> CreatePromotion(CreatePromotionRequest request, User currentUser)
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

        _auditLogService.Log(
            AuditedEntity.Promotion,
            addedPromotion.Id,
            AuditAction.Create,
            BuildCreateDescription(addedPromotion),
            currentUser);

        return await Task.FromResult(_mapper.Map<PromotionResponse>(addedPromotion));
    }

    public async Task<PromotionResponse> UpdatePromotion(Guid id, UpdatePromotionRequest request, User currentUser)
    {
        _validator.ValidateForUpdate(request);

        var promotion = _promotionRepository.Get(p => p.Id == id);

        var snapshot = new Promotion
        {
            Id = promotion.Id,
            Name = promotion.Name,
            ValidFrom = promotion.ValidFrom,
            ValidTo = promotion.ValidTo,
            DiscountPercentage = promotion.DiscountPercentage,
        };

        promotion.Name = request.Name;
        promotion.ValidFrom = DateOnly.ParseExact(request.ValidFrom, "yyyy-MM-dd", null);
        promotion.ValidTo = DateOnly.ParseExact(request.ValidTo, "yyyy-MM-dd", null);
        promotion.DiscountPercentage = request.DiscountPercentage;

        _promotionRepository.Update(promotion);

        _auditLogService.Log(
            AuditedEntity.Promotion,
            promotion.Id,
            AuditAction.Update,
            BuildUpdateDescription(snapshot, promotion),
            currentUser);

        return await Task.FromResult(_mapper.Map<PromotionResponse>(promotion));
    }

    public Task<List<PromotionResponse>> GetPromotions(GetPromotionsRequest request, bool isAdmin)
    {
        var includeAll = isAdmin && request.IncludeAll;
        var productLine = NormalizeOptionalFilter(request.ProductLine);
        var productCode = NormalizeOptionalFilter(request.ProductCode);
        var effectiveDate = includeAll
            ? DateOnly.MinValue
            : ParseEffectiveDate(request.Date);
        var promotions = _promotionRepository.GetAll(
            p => (includeAll || (effectiveDate >= p.ValidFrom && effectiveDate <= p.ValidTo))
                && (
                    (productLine == null && productCode == null)
                    || p.Products.Any(prod =>
                        (productLine == null || prod.ProductLine == productLine)
                        && (productCode == null || prod.Code == productCode))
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

    private static string? NormalizeOptionalFilter(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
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
            throw new ValidationException("date", "Date must have the format yyyy-MM-dd");
        }

        return parsed;
    }

    private static string BuildCreateDescription(Promotion promotion)
    {
        return $"Promotion created. Name: '{promotion.Name}'.";
    }

    private static string BuildUpdateDescription(Promotion before, Promotion after)
    {
        var changes = new List<string>();

        if(before.Name != after.Name)
        {
            changes.Add($"Name: '{before.Name}' -> '{after.Name}'");
        }

        if(before.ValidFrom != after.ValidFrom)
        {
            changes.Add($"ValidFrom: {before.ValidFrom:yyyy-MM-dd} -> {after.ValidFrom:yyyy-MM-dd}");
        }

        if(before.ValidTo != after.ValidTo)
        {
            changes.Add($"ValidTo: {before.ValidTo:yyyy-MM-dd} -> {after.ValidTo:yyyy-MM-dd}");
        }

        if(before.DiscountPercentage != after.DiscountPercentage)
        {
            changes.Add($"DiscountPercentage: {before.DiscountPercentage} -> {after.DiscountPercentage}");
        }

        return changes.Count == 0
            ? "Promotion updated. No field changes detected."
            : $"Promotion updated. {string.Join("; ", changes)}.";
    }
}
