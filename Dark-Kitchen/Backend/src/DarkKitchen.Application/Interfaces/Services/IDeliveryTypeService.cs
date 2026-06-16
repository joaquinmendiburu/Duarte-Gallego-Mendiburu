using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.DTOs.DeliveryType.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IDeliveryTypeService
{
    Task<List<DeliveryTypeResponse>> GetDeliveryTypes();
    Task<DeliveryTypeResponse> CreateDeliveryType(CreateDeliveryTypeRequest request);
    Task<DeliveryTypeResponse> UpdateDeliveryType(Guid id, UpdateDeliveryTypeRequest request);
}
