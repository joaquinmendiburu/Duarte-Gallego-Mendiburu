using DarkKitchen.Application.DTOs.DeliveryType.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IDeliveryTypeService
{
    Task<List<DeliveryTypeResponse>> GetDeliveryTypes();
}
