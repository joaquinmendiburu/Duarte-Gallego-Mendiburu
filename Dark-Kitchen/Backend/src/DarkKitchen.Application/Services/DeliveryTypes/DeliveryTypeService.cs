using AutoMapper;
using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.DTOs.DeliveryType.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.DeliveryTypes;

public sealed class DeliveryTypeService(
    IRepository<DeliveryType> deliveryTypeRepository,
    IMapper mapper,
    IDeliveryTypeValidator validator) : IDeliveryTypeService
{
    private readonly IRepository<DeliveryType> _deliveryTypeRepository = deliveryTypeRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IDeliveryTypeValidator _validator = validator;

    public Task<List<DeliveryTypeResponse>> GetDeliveryTypes()
    {
        var deliveryTypes = _deliveryTypeRepository.GetAll();
        return Task.FromResult(deliveryTypes.Select(_mapper.Map<DeliveryTypeResponse>).ToList());
    }

    public Task<DeliveryTypeResponse> CreateDeliveryType(CreateDeliveryTypeRequest request)
    {
        _validator.ValidateForCreation(request);

        var normalizedName = request.Name.Trim();
        var normalizedNameUpper = normalizedName.ToUpper();

        if(_deliveryTypeRepository.Exist(d => d.Name.Trim().ToUpper() == normalizedNameUpper))
        {
            throw new EntityAlreadyExistsException("DeliveryType", $"Name '{request.Name}'");
        }

        var deliveryType = new DeliveryType
        {
            Name = normalizedName,
            ShippingCost = request.ShippingCost,
            IsActive = request.IsActive,
        };

        var added = _deliveryTypeRepository.Add(deliveryType);
        return Task.FromResult(_mapper.Map<DeliveryTypeResponse>(added));
    }

    public Task<DeliveryTypeResponse> UpdateDeliveryType(Guid id, UpdateDeliveryTypeRequest request)
    {
        _validator.ValidateForUpdate(request);

        var deliveryType = _deliveryTypeRepository.Get(d => d.Id == id);

        var normalizedName = request.Name.Trim();
        var normalizedNameUpper = normalizedName.ToUpper();

        if(_deliveryTypeRepository.Exist(d =>
                d.Id != id && d.Name.Trim().ToUpper() == normalizedNameUpper))
        {
            throw new EntityAlreadyExistsException("DeliveryType", $"Name '{request.Name}'");
        }

        deliveryType.Name = normalizedName;
        deliveryType.ShippingCost = request.ShippingCost;
        deliveryType.IsActive = request.IsActive;

        _deliveryTypeRepository.Update(deliveryType);
        return Task.FromResult(_mapper.Map<DeliveryTypeResponse>(deliveryType));
    }
}
