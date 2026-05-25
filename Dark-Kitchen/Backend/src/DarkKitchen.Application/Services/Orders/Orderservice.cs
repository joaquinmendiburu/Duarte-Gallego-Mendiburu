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

    private readonly IRepository<Order> _orderRepository = orderRepository;
    private readonly IRepository<Product> _productRepository = productRepository;
    private readonly IRepository<Promotion> _promotionRepository = promotionRepository;
    private readonly IRepository<DeliveryType> _deliveryTypeRepository = deliveryTypeRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IOrderValidator _validator = validator;
    public async Task<OrderResponse> CreateOrder(CreateOrderRequest request, Guid clientId)
    {
        _validator.ValidateForCreation(request);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var items = new List<OrderItem>();

        var deliveryType = _deliveryTypeRepository.Get(dt => dt.Name == request.DeliveryType);

        if(!deliveryType.IsActive)
        {
            throw new InvalidRequestException($"Delivery type '{request.DeliveryType}' is not available");
        }

        foreach(var itemReq in request.Items!)
        {
            var product = _productRepository
                .GetAll(p => p.Code == itemReq.ProductCode)
                .FirstOrDefault()
                ?? throw new InvalidRequestException(
                    $"Product with code {itemReq.ProductCode} not found");

            if(!product.IsActive)
            {
                throw new InactiveProductException(itemReq.ProductCode!);
            }

            var bestPromotion = _promotionRepository
                .GetAll(
                    p => p.ValidFrom <= today && p.ValidTo >= today,
                    p => p.Products)
                .Where(p => p.Products.Any(pr => pr.Code == itemReq.ProductCode))
                .MaxBy(p => p.DiscountPercentage);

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

        var subtotal = items.Sum(i => i.UnitPrice * i.Quantity);
        var discount = items.Sum(i => i.UnitPrice * i.Quantity * (i.AppliedDiscountPercentage ?? 0m) / 100m);
        var subtotalAfterDiscount = subtotal - discount;
        var iva = subtotalAfterDiscount * IvaRate;

        var shippingCost = deliveryType.ShippingCost;
        var total = subtotalAfterDiscount + iva + shippingCost;

        var order = new Order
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
            Subtotal = subtotal,
            Discount = discount,
            SubtotalAfterDiscount = subtotalAfterDiscount,
            Iva = iva,
            ShippingCost = shippingCost,
            Total = total
        };

        var added = _orderRepository.Add(order);
        return await Task.FromResult(_mapper.Map<OrderResponse>(added));
    }

    public async Task<OrderStateResponse> UpdateState(Guid orderId, string action, Roles userRole)
    {
        var normalized = action.Replace("-", string.Empty);
        if (!Enum.TryParse<OrderAction>(normalized, ignoreCase: true, out var parsedAction))
        {
            throw new ValidationException("action", $"Invalid action: {action}");
        }

        if (parsedAction == OrderAction.Cancel && userRole != Roles.Admin)
        {
            throw new ForbiddenOperationException("Only Admin can cancel orders");
        }

        var order = _orderRepository.Get(o => o.Id == orderId);
        order.TransitionTo(parsedAction);
        _orderRepository.Update(order);

        return await Task.FromResult(_mapper.Map<OrderStateResponse>(order));
    }

    public Task<OrderDetailResponse> GetOrderById(Guid id)
    {
        var order = _orderRepository.Get(o => o.Id == id, o => o.Client, o => o.Items);
        return Task.FromResult(_mapper.Map<OrderDetailResponse>(order));
    }

    public Task<IEnumerable<MyOrderSummaryResponse>> GetMyOrders(GetMyOrdersRequest request, Guid clientId)
    {
        if(request.DateFrom.HasValue && request.DateTo.HasValue && request.DateTo < request.DateFrom)
        {
            throw new ValidationException("dateTo", "dateTo must be greater than or equal to dateFrom");
        }

        OrderStatus? statusFilter = null;
        if(request.Status is not null)
        {
            if(!Enum.TryParse<OrderStatus>(request.Status, out var parsed))
            {
                throw new ValidationException("status", $"Invalid status: {request.Status}");
            }

            statusFilter = parsed;
        }

        var dateFrom = request.DateFrom?.ToDateTime(TimeOnly.MinValue);
        var dateTo = request.DateTo?.ToDateTime(TimeOnly.MaxValue);

        var orders = _orderRepository.GetAll(
            o => o.ClientId == clientId
                && (statusFilter == null || o.Status == statusFilter)
                && (dateFrom == null || o.CreatedAt >= dateFrom)
                && (dateTo == null || o.CreatedAt <= dateTo),
            o => o.Client,
            o => o.Items);

        return Task.FromResult(orders.Select(o =>
        {
            var response = _mapper.Map<MyOrderSummaryResponse>(o);
            response.TotalProducts = o.Items.Sum(i => i.Quantity);
            return response;
        }));
    }

    public Task<IEnumerable<OrderSummaryResponse>> GetOrders(GetOrdersRequest request)
    {
        if(request.DateTo < request.DateFrom)
        {
            throw new ValidationException("dateTo", "dateTo must be greater than or equal to dateFrom");
        }

        var dateFrom = request.DateFrom!.Value.ToDateTime(TimeOnly.MinValue);
        var dateTo = request.DateTo!.Value.ToDateTime(TimeOnly.MaxValue);

        OrderStatus? statusFilter = null;
        if(request.Status is not null)
        {
            if(!Enum.TryParse<OrderStatus>(request.Status, out var parsed))
            {
                throw new ValidationException("status", $"Invalid status: {request.Status}");
            }

            statusFilter = parsed;
        }

        var orders = _orderRepository.GetAll(
            o => o.CreatedAt >= dateFrom && o.CreatedAt <= dateTo
                && (statusFilter == null || o.Status == statusFilter)
                && (request.Address == null || (o.Address.Street + " " + o.Address.DoorNumber).ToLower().Contains(request.Address.ToLower())),
            o => o.Client,
            o => o.Items);

        return Task.FromResult(orders.Select(_mapper.Map<OrderSummaryResponse>));
    }
}
