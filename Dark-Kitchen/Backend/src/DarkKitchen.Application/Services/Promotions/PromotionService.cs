using AutoMapper;
using DarkKitchen.Application.DTOs.Promotion.Request;
using DarkKitchen.Application.DTOs.Promotion.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Promotions;

public class PromotionService(
    IRepository<Promotion> promotionRepository,
    IMapper mapper,
    IPromotionValidator validator
) : IPromotionService
{
    private readonly IRepository<Promotion> _promotionRepository = promotionRepository;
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
        var p = _promotionRepository.Get(prom => prom.Id == id);

        p.Name = request.Name;
        p.ValidFrom = DateOnly.ParseExact(request.ValidFrom, "yyyy-MM-dd", null);
        p.ValidTo = DateOnly.ParseExact(request.ValidTo, "yyyy-MM-dd", null);
        p.DiscountPercentage = request.DiscountPercentage;

        _promotionRepository.Update(p);
        return await Task.FromResult(_mapper.Map<PromotionResponse>(p));
    }

    public Task<List<PromotionResponse>> GetPromotions(GetPromotionsRequest request, bool isAdmin)
    {
        throw new NotImplementedException();
    }
}
