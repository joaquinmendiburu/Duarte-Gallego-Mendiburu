using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Domain.Enums;

namespace DarkKitchen.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrder(CreateOrderRequest request, Guid clientId);
    Task<OrderStateResponse> UpdateState(Guid orderId, string newState, Roles userRole);
    Task<OrderDetailResponse> GetOrderById(Guid id);
    Task<IEnumerable<OrderSummaryResponse>> GetOrders(GetOrdersRequest request);
    Task<IEnumerable<MyOrderSummaryResponse>> GetMyOrders(GetMyOrdersRequest request, Guid clientId);
}
