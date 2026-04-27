using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Orders;

namespace DarkKitchen.Application.Tests.Orders;

[TestClass]
public class OrderValidatorTests
{
    private IOrderValidator _validator = null!;
    private CreateOrderRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new OrderValidator();
        _validRequest = new CreateOrderRequest
        {
            DeliveryType = "express",
            Address = new AddressRequest { Street = "18 de Julio", DoorNumber = "1234" },
            Items = [new OrderItemRequest { ProductCode = "BURG001", Quantity = 2 }]
        };
    }

    [TestMethod]
    public void ValidateForCreation_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForCreation(_validRequest);
    }
}
