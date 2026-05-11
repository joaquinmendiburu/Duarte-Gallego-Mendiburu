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

    [TestInitialize]
    public void Setup()
    {
        _deliveryTypeServiceMock = new Mock<IDeliveryTypeService>();
        _controller = new DeliveryTypesController(_deliveryTypeServiceMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
    }

    [TestMethod]
    public async Task GetDeliveryTypes_WhenCalled_ShouldReturnOk()
    {
        var expected = new List<DeliveryTypeResponse>
        {
            new() { Id = Guid.NewGuid(), Name = "Envío express", ShippingCost = 250m, IsActive = true },
            new() { Id = Guid.NewGuid(), Name = "Envío en el día", ShippingCost = 200m, IsActive = true },
            new() { Id = Guid.NewGuid(), Name = "Envío día siguiente", ShippingCost = 180m, IsActive = true },
        };

        _deliveryTypeServiceMock
            .Setup(s => s.GetDeliveryTypes())
            .ReturnsAsync(expected);

        var result = await _controller.GetDeliveryTypes();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expected, ok.Value);
    }
}
