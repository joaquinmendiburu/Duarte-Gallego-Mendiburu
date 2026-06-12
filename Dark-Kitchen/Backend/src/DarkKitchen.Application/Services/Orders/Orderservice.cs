using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Interfaces;

namespace DarkKitchen.Application.Services.Orders;

public sealed class OrderService(
    IRepository<Order> orderRepository,
    IRepository<Product> productRepository,
    IRepository<Promotion> promotionRepository,
    IRepository<DeliveryType> deliveryTypeRepository,
    IMapper mapper,
    IOrderValidator validator) : IOrderService
{
    private const decimal IvaRate = 0.22m;

    public async Task<OrderResponse> CreateOrder(CreateOrderRequest request, Guid clientId)
    {
        validator.ValidateForCreation(request);

        var deliveryType = GetActiveDeliveryType(request.DeliveryType!);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var items = BuildOrderItems(request.Items!, today);
        var totals = CalculateTotals(items, deliveryType.ShippingCost);
        var order = BuildOrder(request, clientId, items, totals);

        var added = orderRepository.Add(order);
        return await Task.FromResult(mapper.Map<OrderResponse>(added));
    }

    private DeliveryType GetActiveDeliveryType(string deliveryTypeName)
    {
        var deliveryType = deliveryTypeRepository.Get(dt => dt.Name == deliveryTypeName);
        if(!deliveryType.IsActive)
        {
            throw new InvalidRequestException($"Delivery type '{deliveryTypeName}' is not available");
        }

        return deliveryType;
    }

    private List<OrderItem> BuildOrderItems(IList<OrderItemRequest> itemRequests, DateOnly today)
    {
        var items = new List<OrderItem>();
        foreach(var itemReq in itemRequests)
        {
            var product = GetActiveProduct(itemReq.ProductCode!);
            var bestPromotion = FindBestPromotion(itemReq.ProductCode!, today);

            var discountPct = bestPromotion?.DiscountPercentage ?? 0m;
            var lineSubtotal = product.Price * itemReq.Quantity;
            var lineDiscount = lineSubtotal * discountPct / 100m;

            items.Add(new OrderItem
            {
                ProductCode = product.Code,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = itemReq.Quantity,
                AppliedDiscountPercentage = bestPromotion is not null ? discountPct : null,
                AppliedPromotionName = bestPromotion?.Name,
                LineTotal = lineSubtotal - lineDiscount
            });
        }

        return items;
    }

    private Product GetActiveProduct(string productCode)
    {
        var product = productRepository
            .GetAll(p => p.Code == productCode)
            .FirstOrDefault()
            ?? throw new InvalidRequestException($"Product with code {productCode} not found");

        if(!product.IsActive)
        {
            throw new InactiveProductException(productCode);
        }

        return product;
    }

    private Promotion? FindBestPromotion(string productCode, DateOnly today)
    {
        return promotionRepository
            .GetAll(
                p => p.ValidFrom <= today && p.ValidTo >= today,
                p => p.Products)
            .Where(p => p.Products.Any(pr => pr.Code == productCode))
            .MaxBy(p => p.DiscountPercentage);
    }

    private sealed record OrderTotals(decimal Subtotal, decimal Discount, decimal SubtotalAfterDiscount, decimal Iva, decimal ShippingCost, decimal Total);

    private static OrderTotals CalculateTotals(List<OrderItem> items, decimal shippingCost)
    {
        var subtotal = items.Sum(i => i.UnitPrice * i.Quantity);
        var discount = items.Sum(i => i.UnitPrice * i.Quantity * (i.AppliedDiscountPercentage ?? 0m) / 100m);
        var subtotalAfterDiscount = subtotal - discount;
        var iva = subtotalAfterDiscount * IvaRate;
        var total = subtotalAfterDiscount + iva + shippingCost;
        return new OrderTotals(subtotal, discount, subtotalAfterDiscount, iva, shippingCost, total);
    }

    private static Order BuildOrder(CreateOrderRequest request, Guid clientId, List<OrderItem> items, OrderTotals totals)
    {
        return new()
        {
            ClientId = clientId,
            DeliveryType = request.DeliveryType!,
            Address = new OrderAddress
            {
                Street = request.Address!.Street!,
                DoorNumber = request.Address.DoorNumber!,
                Apartment = request.Address.Apartment
            },
            Items = items,
            Subtotal = totals.Subtotal,
            Discount = totals.Discount,
            SubtotalAfterDiscount = totals.SubtotalAfterDiscount,
            Iva = totals.Iva,
            ShippingCost = totals.ShippingCost,
            Total = totals.Total
        };
    }

    public async Task<OrderStateResponse> UpdateState(Guid orderId, string action, Roles userRole)
    {
        var parsedAction = ParseAction(action);
        ValidateActionPermission(parsedAction, userRole);

        var order = orderRepository.Get(o => o.Id == orderId);
        order.TransitionTo(parsedAction);
        orderRepository.Update(order);

        return await Task.FromResult(mapper.Map<OrderStateResponse>(order));
    }

    private static OrderAction ParseAction(string action)
    {
        var normalized = action.Replace("-", string.Empty);
        if(!Enum.TryParse<OrderAction>(normalized, ignoreCase: true, out var parsedAction))
        {
            throw new ValidationException("action", $"Invalid action: {action}");
        }

        return parsedAction;
    }

    private static void ValidateActionPermission(OrderAction action, Roles userRole)
    {
        if(action == OrderAction.Cancel && userRole != Roles.Admin)
        {
            throw new ForbiddenOperationException("Only Admin can cancel orders");
        }
    }

    public Task<OrderDetailResponse> GetOrderById(Guid id)
    {
        var order = orderRepository.Get(o => o.Id == id, o => o.Client, o => o.Items);
        return Task.FromResult(mapper.Map<OrderDetailResponse>(order));
    }

    public Task<IEnumerable<OrderSummaryResponse>> GetOrders(GetOrdersRequest request)
    {
        ValidateDateRange(request);
        var statusFilter = ParseStatusFilter(request.Status);
        var dateFrom = request.DateFrom!.Value.ToDateTime(TimeOnly.MinValue);
        var dateTo = request.DateTo!.Value.ToDateTime(TimeOnly.MaxValue);

        var orders = orderRepository.GetAll(
            BuildOrdersFilter(dateFrom, dateTo, statusFilter, request.Address),
            o => o.Client,
            o => o.Items);

        return Task.FromResult(orders.Select(mapper.Map<OrderSummaryResponse>));
    }

    private static void ValidateDateRange(GetOrdersRequest request)
    {
        if(request.DateFrom is null)
        {
            throw new ValidationException("dateFrom", "dateFrom is required");
        }

        if(request.DateTo is null)
        {
            throw new ValidationException("dateTo", "dateTo is required");
        }

        if(request.DateTo < request.DateFrom)
        {
            throw new ValidationException("dateTo", "dateTo must be greater than or equal to dateFrom");
        }
    }

    private static OrderStatus? ParseStatusFilter(string? status)
    {
        if(status is null)
        {
            return null;
        }

        if(!Enum.TryParse<OrderStatus>(status, out var parsed))
        {
            throw new ValidationException("status", $"Invalid status: {status}");
        }

        return parsed;
    }

    private static Expression<Func<Order, bool>> BuildOrdersFilter(
        DateTime dateFrom, DateTime dateTo, OrderStatus? statusFilter, string? address)
    {
        return o => o.CreatedAt >= dateFrom && o.CreatedAt <= dateTo
            && (statusFilter == null || o.Status == statusFilter)
            && (address == null || (o.Address.Street + " " + o.Address.DoorNumber).ToLower().Contains(address.ToLower()));
    }
}
