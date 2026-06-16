using DarkKitchen.Application.DTOs.DeliveryType.Request;
using DarkKitchen.Application.DTOs.DeliveryType.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class DeliveryTypesControllerTests
{
    private Mock<IDeliveryTypeService> _deliveryTypeServiceMock = null!;
    private DeliveryTypesController _controller = null!;
    private CreateDeliveryTypeRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _deliveryTypeServiceMock = new Mock<IDeliveryTypeService>();
        _controller = new DeliveryTypesController(_deliveryTypeServiceMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        _validRequest = new CreateDeliveryTypeRequest
        {
            Name = "Night Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };
    }

    [TestMethod]
    public async Task Get_WhenValidRequest_ShouldReturnOk()
    {
        var expectedResponse = new List<DeliveryTypeResponse>
        {
            new() { Id = Guid.NewGuid(), Name = "Express Delivery", ShippingCost = 250m, IsActive = true },
            new() { Id = Guid.NewGuid(), Name = "Same-Day Delivery", ShippingCost = 200m, IsActive = true },
            new() { Id = Guid.NewGuid(), Name = "Next-Day Delivery", ShippingCost = 180m, IsActive = true },
        };

        _deliveryTypeServiceMock
            .Setup(s => s.GetDeliveryTypes())
            .ReturnsAsync(expectedResponse);

        var result = await _controller.GetDeliveryTypes();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        var expectedResponse = new DeliveryTypeResponse
        {
            Id = Guid.NewGuid(),
            Name = "Night Delivery",
            ShippingCost = 300m,
            IsActive = true,
        };

        _deliveryTypeServiceMock
            .Setup(s => s.CreateDeliveryType(It.IsAny<CreateDeliveryTypeRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.CreateDeliveryType(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }

    [TestMethod]
    public async Task Put_WhenValidRequest_ShouldReturnOk()
    {
        var id = Guid.NewGuid();
        var request = new UpdateDeliveryTypeRequest
        {
            Name = "Premium Night Delivery",
            ShippingCost = 350m,
            IsActive = true,
        };
        var expectedResponse = new DeliveryTypeResponse
        {
            Id = id,
            Name = "Premium Night Delivery",
            ShippingCost = 350m,
            IsActive = true,
        };

        _deliveryTypeServiceMock
            .Setup(s => s.UpdateDeliveryType(id, It.IsAny<UpdateDeliveryTypeRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.UpdateDeliveryType(id, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }
}
