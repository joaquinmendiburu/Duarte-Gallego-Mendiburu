using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrder(CreateOrderRequest request, Guid clientId);
}
