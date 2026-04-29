using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.WebAPI.Controllers;
using DarkKitchen.WebAPI.Filters.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class OrdersControllerTests
{
    private Mock<IOrderService> _orderServiceMock = null!;
    private OrdersController _controller = null!;
    private CreateOrderRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _controller = new OrdersController(_orderServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = Guid.NewGuid(), Role = Roles.Client };

        _validRequest = new CreateOrderRequest
        {
            DeliveryType = "express",
            Address = new AddressRequest { Street = "18 de Julio", DoorNumber = "1234" },
            Items = [new OrderItemRequest { ProductCode = "BURG001", Quantity = 2 }]
        };
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturn201()
    {
        var expected = new OrderResponse { Id = Guid.NewGuid(), Status = "Pendiente" };
        _orderServiceMock
            .Setup(s => s.CreateOrder(It.IsAny<CreateOrderRequest>(), It.IsAny<Guid>()))
            .ReturnsAsync(expected);

        var result = await _controller.CreateOrder(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expected, created.Value);
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldPassClientIdToService()
    {
        var clientId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = clientId, Role = Roles.Client };

        _orderServiceMock
            .Setup(s => s.CreateOrder(It.IsAny<CreateOrderRequest>(), clientId))
            .ReturnsAsync(new OrderResponse());

        await _controller.CreateOrder(_validRequest);

        _orderServiceMock.Verify(s => s.CreateOrder(It.IsAny<CreateOrderRequest>(), clientId), Times.Once);
    }

    [TestMethod]
    public async Task Patch_WhenValidTransition_ShouldReturn200()
    {
        var orderId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = Guid.NewGuid(), Role = Roles.Admin };

        var expected = new OrderStateResponse { Id = orderId, Status = "Preparado", UpdatedAt = DateTime.UtcNow };
        _orderServiceMock
            .Setup(s => s.UpdateState(orderId, "Preparado", Roles.Admin))
            .ReturnsAsync(expected);

        var result = await _controller.UpdateOrderState(orderId, new UpdateOrderStateRequest { State = "Preparado" });

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expected, ok.Value);
    }

    [TestMethod]
    public async Task Patch_WhenValidTransition_ShouldPassRoleToService()
    {
        var orderId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = Guid.NewGuid(), Role = Roles.Dispatcher };

        _orderServiceMock
            .Setup(s => s.UpdateState(orderId, "Preparado", Roles.Dispatcher))
            .ReturnsAsync(new OrderStateResponse());

        await _controller.UpdateOrderState(orderId, new UpdateOrderStateRequest { State = "Preparado" });

        _orderServiceMock.Verify(s => s.UpdateState(orderId, "Preparado", Roles.Dispatcher), Times.Once);
    }

    [TestMethod]
    public async Task GetById_WhenOrderExists_ShouldReturn200WithOrderDetail()
    {
        var orderId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = Guid.NewGuid(), Role = Roles.Admin };

        var expected = new OrderDetailResponse { Id = orderId };
        _orderServiceMock
            .Setup(s => s.GetOrderById(orderId))
            .ReturnsAsync(expected);

        var result = await _controller.GetOrderById(orderId);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expected, ok.Value);
    }

    [TestMethod]
    public async Task GetOrders_WhenRequestHasAllFilters_ShouldForwardRequestToService()
    {
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = Guid.NewGuid(), Role = Roles.Admin };
        var request = new GetOrdersRequest
        {
            DateFrom = new DateOnly(2026, 1, 1),
            DateTo = new DateOnly(2026, 3, 31),
            Status = "Pendiente",
            Address = "18 de Julio"
        };

        _orderServiceMock
            .Setup(s => s.GetOrders(It.IsAny<GetOrdersRequest>()))
            .ReturnsAsync([]);

        await _controller.GetOrders(request);

        _orderServiceMock.Verify(
            s => s.GetOrders(It.Is<GetOrdersRequest>(r =>
                r.DateFrom == new DateOnly(2026, 1, 1)
                && r.DateTo == new DateOnly(2026, 3, 31)
                && r.Status == "Pendiente"
                && r.Address == "18 de Julio")),
            Times.Once);
    }

    [TestMethod]
    public async Task GetOrders_WhenCalled_ShouldReturn200WithList()
    {
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = Guid.NewGuid(), Role = Roles.Admin };
        var expected = new List<OrderSummaryResponse> { new() { Id = Guid.NewGuid() } };

        _orderServiceMock
            .Setup(s => s.GetOrders(It.IsAny<GetOrdersRequest>()))
            .ReturnsAsync(expected);

        var result = await _controller.GetOrders(new GetOrdersRequest());

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expected, ok.Value);
    }

    [TestMethod]
    public async Task GetMyOrders_WhenCalled_ShouldReturn200WithList()
    {
        var clientId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = clientId, Role = Roles.Client };
        var expected = new List<MyOrderSummaryResponse> { new() { Id = Guid.NewGuid() } };

        _orderServiceMock
            .Setup(s => s.GetMyOrders(It.IsAny<GetMyOrdersRequest>(), clientId))
            .ReturnsAsync(expected);

        var result = await _controller.GetMyOrders(new GetMyOrdersRequest());

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expected, ok.Value);
    }

    [TestMethod]
    public async Task GetMyOrders_WhenCalled_ShouldPassClientIdToService()
    {
        var clientId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = clientId, Role = Roles.Client };

        _orderServiceMock
            .Setup(s => s.GetMyOrders(It.IsAny<GetMyOrdersRequest>(), clientId))
            .ReturnsAsync([]);

        await _controller.GetMyOrders(new GetMyOrdersRequest());

        _orderServiceMock.Verify(s => s.GetMyOrders(It.IsAny<GetMyOrdersRequest>(), clientId), Times.Once);
    }
}
