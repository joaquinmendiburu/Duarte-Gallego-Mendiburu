using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Orders;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Orders;

[TestClass]
public class OrderServiceTests
{
    private Mock<IRepository<Order>> _orderRepositoryMock = null!;
    private Mock<IRepository<Product>> _productRepositoryMock = null!;
    private Mock<IRepository<Promotion>> _promotionRepositoryMock = null!;
    private Mock<IRepository<DeliveryType>> _deliveryTypeRepositoryMock = null!;

    private Mock<IMapper> _mapperMock = null!;
    private Mock<IOrderValidator> _validatorMock = null!;
    private IOrderService _service = null!;

    private static readonly Guid _clientId = Guid.NewGuid();
    private CreateOrderRequest _validRequest = null!;
    private Product _activeProduct = null!;

    [TestInitialize]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IRepository<Order>>();
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _promotionRepositoryMock = new Mock<IRepository<Promotion>>();
        _deliveryTypeRepositoryMock = new Mock<IRepository<DeliveryType>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IOrderValidator>();

        _service = new OrderService(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _promotionRepositoryMock.Object,
            _deliveryTypeRepositoryMock.Object,
            _mapperMock.Object,
            _validatorMock.Object);

        _orderRepositoryMock
            .Setup(r => r.Add(It.IsAny<Order>()))
            .Returns((Order o) => o);

        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(new DeliveryType { Name = "express", ShippingCost = 200m, IsActive = true });

        _activeProduct = new Product
        {
            Code = "BURG001",
            Name = "Combo Burger XL",
            Price = 490m,
            IsActive = true
        };

        _validRequest = new CreateOrderRequest
        {
            DeliveryType = "express",
            Address = new AddressRequest { Street = "18 de Julio", DoorNumber = "1234" },
            Items = [new OrderItemRequest { ProductCode = "BURG001", Quantity = 2 }]
        };
    }

    [TestMethod]
    public async Task CreateOrder_WhenValidRequest_ShouldReturnOrderResponse()
    {
        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([_activeProduct]);

        _promotionRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Promotion, bool>>>(),
                It.IsAny<Expression<Func<Promotion, object>>>()))
            .Returns([]);

        var expectedResponse = new OrderResponse { Id = Guid.NewGuid(), Status = "Pending" };
        _mapperMock.Setup(m => m.Map<OrderResponse>(It.IsAny<Order>())).Returns(expectedResponse);

        var result = await _service.CreateOrder(_validRequest, _clientId);

        Assert.AreEqual(expectedResponse, result);
        _orderRepositoryMock.Verify(r => r.Add(It.Is<Order>(o =>
            o.ClientId == _clientId &&
            o.Items.Count == 1 &&
            o.Subtotal == 980m &&
            o.Discount == 0m &&
            o.SubtotalAfterDiscount == 980m &&
            o.ShippingCost == 200m &&
            o.Total == 1395.6m)), Times.Once);
    }

    [TestMethod]
    public async Task CreateOrder_WhenProductCodeNotFound_ShouldThrowInvalidRequestException()
    {
        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([]);

        var exception = await Assert.ThrowsExceptionAsync<InvalidRequestException>(() =>
            _service.CreateOrder(_validRequest, _clientId));

        Assert.AreEqual("Product with code BURG001 not found", exception.Message);
    }

    [TestMethod]
    public async Task CreateOrder_WhenProductIsInactive_ShouldThrowInactiveProductException()
    {
        var inactiveProduct = new Product { Code = "BURG001", Name = "Burger", Price = 490m, IsActive = false };
        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([inactiveProduct]);

        var exception = await Assert.ThrowsExceptionAsync<InactiveProductException>(() =>
            _service.CreateOrder(_validRequest, _clientId));

        Assert.AreEqual("Product BURG001 is inactive", exception.Message);
    }

    [TestMethod]
    public async Task CreateOrder_WhenProductHasNoPromotion_ShouldApplyNoDiscount()
    {
        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([_activeProduct]);

        _promotionRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Promotion, bool>>>(),
                It.IsAny<Expression<Func<Promotion, object>>>()))
            .Returns([]);

        Order? capturedOrder = null;
        _orderRepositoryMock
            .Setup(r => r.Add(It.IsAny<Order>()))
            .Callback<Order>(o => capturedOrder = o)
            .Returns((Order o) => o);

        _mapperMock.Setup(m => m.Map<OrderResponse>(It.IsAny<Order>())).Returns(new OrderResponse());

        await _service.CreateOrder(_validRequest, _clientId);

        Assert.IsNotNull(capturedOrder);
        Assert.AreEqual(0m, capturedOrder!.Discount);
        Assert.IsNull(capturedOrder.Items[0].AppliedPromotionName);
    }

    [TestMethod]
    public async Task CreateOrder_WhenProductHasPromotion_ShouldApplyDiscount()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var promo = new Promotion
        {
            Name = "Black Friday",
            DiscountPercentage = 10m,
            ValidFrom = today.AddDays(-1),
            ValidTo = today.AddDays(1),
            Products = [_activeProduct]
        };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([_activeProduct]);

        _promotionRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Promotion, bool>>>(),
                It.IsAny<Expression<Func<Promotion, object>>>()))
            .Returns([promo]);

        Order? capturedOrder = null;
        _orderRepositoryMock
            .Setup(r => r.Add(It.IsAny<Order>()))
            .Callback<Order>(o => capturedOrder = o)
            .Returns((Order o) => o);

        _mapperMock.Setup(m => m.Map<OrderResponse>(It.IsAny<Order>())).Returns(new OrderResponse());

        await _service.CreateOrder(_validRequest, _clientId);

        Assert.AreEqual(98m, capturedOrder!.Discount);  // 490 * 2 * 10% = 98
        Assert.AreEqual("Black Friday", capturedOrder.Items[0].AppliedPromotionName);
    }

    [TestMethod]
    public async Task CreateOrder_WhenMultiplePromotions_ShouldApplyHighestDiscount()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var promo10 = new Promotion
        {
            Name = "Promo10",
            DiscountPercentage = 10m,
            ValidFrom = today.AddDays(-1),
            ValidTo = today.AddDays(1),
            Products = [_activeProduct]
        };
        var promo20 = new Promotion
        {
            Name = "Promo20",
            DiscountPercentage = 20m,
            ValidFrom = today.AddDays(-1),
            ValidTo = today.AddDays(1),
            Products = [_activeProduct]
        };

        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([_activeProduct]);

        _promotionRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Promotion, bool>>>(),
                It.IsAny<Expression<Func<Promotion, object>>>()))
            .Returns([promo10, promo20]);

        Order? capturedOrder = null;
        _orderRepositoryMock
            .Setup(r => r.Add(It.IsAny<Order>()))
            .Callback<Order>(o => capturedOrder = o)
            .Returns((Order o) => o);

        _mapperMock.Setup(m => m.Map<OrderResponse>(It.IsAny<Order>())).Returns(new OrderResponse());

        await _service.CreateOrder(_validRequest, _clientId);

        Assert.AreEqual("Promo20", capturedOrder!.Items[0].AppliedPromotionName);
        Assert.AreEqual(20m, capturedOrder.Items[0].AppliedDiscountPercentage);
    }

    [TestMethod]
    public async Task CreateOrder_WhenExpressDelivery_ShouldApplyShippingCost200()
    {
        _productRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns([_activeProduct]);

        _promotionRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Promotion, bool>>>(),
                It.IsAny<Expression<Func<Promotion, object>>>()))
            .Returns([]);

        Order? capturedOrder = null;
        _orderRepositoryMock
            .Setup(r => r.Add(It.IsAny<Order>()))
            .Callback<Order>(o => capturedOrder = o)
            .Returns((Order o) => o);

        _mapperMock.Setup(m => m.Map<OrderResponse>(It.IsAny<Order>())).Returns(new OrderResponse());

        await _service.CreateOrder(_validRequest, _clientId);

        Assert.AreEqual(200m, capturedOrder!.ShippingCost);
    }

    [TestMethod]
    public async Task UpdateState_WhenOrderNotFound_ShouldThrowEntityNotFoundException()
    {
        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>()))
            .Throws(new EntityNotFoundException("Order not found"));

        var exception = await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.UpdateState(Guid.NewGuid(), "Prepare", Roles.Admin));

        Assert.AreEqual("Order not found", exception.Message);
    }

    [TestMethod]
    public async Task UpdateState_WhenInvalidStateString_ShouldThrowValidationException()
    {
        var exception = await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.UpdateState(Guid.NewGuid(), "Invalid-Action", Roles.Admin));

        Assert.AreEqual("Invalid action: Invalid-Action", exception.Message);
    }

    [TestMethod]
    public async Task UpdateState_WhenInvalidStateTransition_ShouldThrowInvalidStateTransitionException()
    {
        var order = new Order();
        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>()))
            .Returns(order);

        var exception = await Assert.ThrowsExceptionAsync<InvalidStateTransitionException>(() =>
            _service.UpdateState(Guid.NewGuid(), "Dispatch", Roles.Admin));

        Assert.AreEqual("Invalid action 'Dispatch' from state 'Pending'", exception.Message);
    }

    [TestMethod]
    public async Task UpdateState_WhenCancelledAndNotAdmin_ShouldThrowForbiddenOperationException()
    {
        var exception = await Assert.ThrowsExceptionAsync<ForbiddenOperationException>(() =>
            _service.UpdateState(Guid.NewGuid(), "Cancel", Roles.Dispatcher));

        Assert.AreEqual("Only Admin can cancel orders", exception.Message);
    }

    [TestMethod]
    public async Task GetOrderById_WhenOrderExists_ShouldReturnOrderDetailResponse()
    {
        var orderId = Guid.NewGuid();
        var order = new Order { Id = orderId };
        var expected = new OrderDetailResponse { Id = orderId };

        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(order);

        _mapperMock
            .Setup(m => m.Map<OrderDetailResponse>(order))
            .Returns(expected);

        var result = await _service.GetOrderById(orderId);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public async Task GetOrderById_WhenCalled_ShouldIncludeClientInRepositoryQuery()
    {
        var orderId = Guid.NewGuid();
        Expression<Func<Order, object>>[] capturedIncludes = [];

        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Callback<Expression<Func<Order, bool>>, Expression<Func<Order, object>>[]>((_, includes) => capturedIncludes = includes)
            .Returns(new Order { Id = orderId });

        _mapperMock
            .Setup(m => m.Map<OrderDetailResponse>(It.IsAny<Order>()))
            .Returns(new OrderDetailResponse());

        await _service.GetOrderById(orderId);

        Assert.IsTrue(capturedIncludes.Length > 0, "Get debe llamarse con al menos un include para cargar el cliente");
    }

    [TestMethod]
    public async Task GetOrders_WhenDateRangeProvided_ShouldFilterByDateRange()
    {
        var dateFrom = new DateOnly(2026, 1, 1);
        var dateTo = new DateOnly(2026, 1, 31);

        var insideRange = new Order { CreatedAt = new DateTime(2026, 1, 15) };
        var outsideRange = new Order { CreatedAt = new DateTime(2026, 2, 1) };
        var orders = new List<Order> { insideRange, outsideRange };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<OrderSummaryResponse>(insideRange))
            .Returns(new OrderSummaryResponse { Id = insideRange.Id });

        var result = await _service.GetOrders(new GetOrdersRequest { DateFrom = dateFrom, DateTo = dateTo });

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(insideRange.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetOrders_WhenStatusProvided_ShouldFilterByStatus()
    {
        var dateFrom = new DateOnly(2026, 1, 1);
        var dateTo = new DateOnly(2026, 12, 31);

        var pending = new Order { Status = OrderStatus.Pending };
        var prepared = new Order { Status = OrderStatus.Prepared };
        var orders = new List<Order> { pending, prepared };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<OrderSummaryResponse>(pending))
            .Returns(new OrderSummaryResponse { Id = pending.Id });

        var result = await _service.GetOrders(new GetOrdersRequest
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            Status = "Pending"
        });

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(pending.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetOrders_WhenAddressProvided_ShouldFilterByStreetAndDoorNumber()
    {
        var dateFrom = new DateOnly(2026, 1, 1);
        var dateTo = new DateOnly(2026, 12, 31);

        var matchingOrder = new Order { Address = new OrderAddress { Street = "18 de Julio", DoorNumber = "1234" } };
        var nonMatchingOrder = new Order { Address = new OrderAddress { Street = "Av. Brasil", DoorNumber = "456" } };
        var orders = new List<Order> { matchingOrder, nonMatchingOrder };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<OrderSummaryResponse>(matchingOrder))
            .Returns(new OrderSummaryResponse { Id = matchingOrder.Id });

        var result = await _service.GetOrders(new GetOrdersRequest
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            Address = "julio 1234"
        });

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(matchingOrder.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetOrders_WhenAllFiltersProvided_ShouldApplyAllFilters()
    {
        var dateFrom = new DateOnly(2026, 1, 1);
        var dateTo = new DateOnly(2026, 1, 31);

        var match = new Order
        {
            Status = OrderStatus.Pending,
            Address = new OrderAddress { Street = "18 de Julio", DoorNumber = "1" },
            CreatedAt = new DateTime(2026, 1, 15)
        };
        var noMatch = new Order
        {
            Status = OrderStatus.Prepared,
            Address = new OrderAddress { Street = "Av. Brasil", DoorNumber = "2" },
            CreatedAt = new DateTime(2026, 1, 15)
        };
        var orders = new List<Order> { match, noMatch };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<OrderSummaryResponse>(match))
            .Returns(new OrderSummaryResponse { Id = match.Id });

        var result = await _service.GetOrders(new GetOrdersRequest
        {
            DateFrom = dateFrom,
            DateTo = dateTo,
            Status = "Pending",
            Address = "julio"
        });

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(match.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetOrders_WhenStatusIsInvalid_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetOrders(new GetOrdersRequest
            {
                DateFrom = new DateOnly(2026, 1, 1),
                DateTo = new DateOnly(2026, 1, 31),
                Status = "EstadoInvalido"
            }));
    }

    [TestMethod]
    public async Task GetOrders_WhenDateToIsBeforeDateFrom_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetOrders(new GetOrdersRequest
            {
                DateFrom = new DateOnly(2026, 1, 31),
                DateTo = new DateOnly(2026, 1, 1)
            }));
    }

    [TestMethod]
    public async Task GetOrders_WhenDateFromIsNull_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetOrders(new GetOrdersRequest
            {
                DateFrom = null,
                DateTo = new DateOnly(2026, 1, 31)
            }));
    }

    [TestMethod]
    public async Task GetOrders_WhenDateToIsNull_ShouldThrowValidationException()
    {
        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetOrders(new GetOrdersRequest
            {
                DateFrom = new DateOnly(2026, 1, 1),
                DateTo = null
            }));
    }

    [TestMethod]
    public async Task GetOrderById_WhenOrderNotFound_ShouldThrowEntityNotFoundException()
    {
        var notFoundId = Guid.NewGuid();
        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Throws(new EntityNotFoundException("Order", notFoundId.ToString()));

        var exception = await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.GetOrderById(Guid.NewGuid()));

        Assert.AreEqual($"Order with id {notFoundId} was not found", exception.Message);
    }

    [TestMethod]
    public async Task GetOrderById_WhenCalled_ShouldIncludeItemsInRepositoryQuery()
    {
        var orderId = Guid.NewGuid();
        Expression<Func<Order, object>>[] capturedIncludes = [];

        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Callback<Expression<Func<Order, bool>>, Expression<Func<Order, object>>[]>((_, includes) => capturedIncludes = includes)
            .Returns(new Order { Id = orderId });

        _mapperMock
            .Setup(m => m.Map<OrderDetailResponse>(It.IsAny<Order>()))
            .Returns(new OrderDetailResponse());

        await _service.GetOrderById(orderId);

        Assert.IsTrue(capturedIncludes.Length > 1, "Get debe llamarse con includes para cargar tanto el cliente como los items");
    }

    [TestMethod]
    public async Task CreateOrder_WhenDeliveryTypeNotFound_ShouldThrowEntityNotFoundException()
    {
        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Throws(new EntityNotFoundException("DeliveryType not found"));

        var exception = await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _service.CreateOrder(_validRequest, _clientId));

        Assert.AreEqual("DeliveryType not found", exception.Message);
    }

    [TestMethod]
    public async Task CreateOrder_WhenDeliveryTypeIsInactive_ShouldThrowInvalidRequestException()
    {
        _deliveryTypeRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<DeliveryType, bool>>>()))
            .Returns(new DeliveryType { Name = "express", ShippingCost = 200m, IsActive = false });

        var exception = await Assert.ThrowsExceptionAsync<InvalidRequestException>(() =>
            _service.CreateOrder(_validRequest, _clientId));

        Assert.AreEqual("Delivery type 'express' is not available", exception.Message);
    }

    [TestMethod]
    public async Task GetOrders_WhenDateToEqualsDateFrom_ShouldReturnOrders()
    {
        var date = new DateOnly(2026, 1, 15);
        var order = new Order { CreatedAt = new DateTime(2026, 1, 15, 12, 0, 0) };
        var orders = new List<Order> { order };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<OrderSummaryResponse>(order))
            .Returns(new OrderSummaryResponse { Id = order.Id });

        var result = await _service.GetOrders(new GetOrdersRequest { DateFrom = date, DateTo = date });

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(order.Id, list[0].Id);
        _orderRepositoryMock.Verify(
            r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()),
            Times.Once);
    }

    [TestMethod]
    public async Task UpdateState_WhenValidTransition_ShouldUpdateOrderAndReturnResponse()
    {
        var orderId = Guid.NewGuid();
        var order = new Order { Id = orderId };

        _orderRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<Order, bool>>>()))
            .Returns(order);

        var expectedResponse = new OrderStateResponse
        {
            Id = orderId,
            Status = "Prepared",
            UpdatedAt = DateTime.UtcNow
        };
        _mapperMock
            .Setup(m => m.Map<OrderStateResponse>(It.IsAny<Order>()))
            .Returns(expectedResponse);

        var result = await _service.UpdateState(orderId, "prepare", Roles.Dispatcher);

        Assert.AreEqual(expectedResponse, result);
        _orderRepositoryMock.Verify(r => r.Update(It.Is<Order>(o => o.Status == OrderStatus.Prepared)), Times.Once);
        _mapperMock.Verify(m => m.Map<OrderStateResponse>(It.Is<Order>(o => o.Id == orderId)), Times.Once);
    }
}
