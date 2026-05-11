using AutoMapper;
using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.DTOs.DeliveryType.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.DeliveryTypes;

public sealed class DeliveryTypeService(
    IRepository<DeliveryType> deliveryTypeRepository,
    IMapper mapper) : IDeliveryTypeService
{
    private readonly IRepository<DeliveryType> _deliveryTypeRepository = deliveryTypeRepository;
    private readonly IMapper _mapper = mapper;

    public Task<List<DeliveryTypeResponse>> GetDeliveryTypes()
    {
        var deliveryTypes = _deliveryTypeRepository.GetAll();
        return Task.FromResult(deliveryTypes.Select(_mapper.Map<DeliveryTypeResponse>).ToList());
    }

    public Task<DeliveryTypeResponse> CreateDeliveryType(CreateDeliveryTypeRequest request)
    {
        _ = request;
        throw new NotImplementedException();
    }
}
