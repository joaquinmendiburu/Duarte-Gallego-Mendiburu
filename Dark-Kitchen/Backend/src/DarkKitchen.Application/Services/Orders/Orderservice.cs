using AutoMapper;
using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Orders;

public class OrderService(
    IRepository<Order> orderRepository,
    IRepository<Product> productRepository,
    IRepository<Promotion> promotionRepository,
    IMapper mapper,
    IOrderValidator validator) : IOrderService
{
    public Task<OrderResponse> CreateOrder(CreateOrderRequest request, Guid clientId)
    {
        throw new NotImplementedException();
    }
}