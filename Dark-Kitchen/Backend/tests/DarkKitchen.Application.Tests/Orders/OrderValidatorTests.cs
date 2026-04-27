using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Orders;
using DarkKitchen.Domain.Exceptions;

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

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("rapido")]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenDeliveryTypeIsInvalid_ShouldThrowValidationException(string? deliveryType)
    {
        _validRequest.DeliveryType = deliveryType;
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenAddressIsNull_ShouldThrowValidationException()
    {
        _validRequest.Address = null;
        _validator.ValidateForCreation(_validRequest);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenStreetIsInvalid_ShouldThrowValidationException(string? street)
    {
        _validRequest.Address!.Street = street;
        _validator.ValidateForCreation(_validRequest);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenDoorNumberIsInvalid_ShouldThrowValidationException(string? doorNumber)
    {
        _validRequest.Address!.DoorNumber = doorNumber;
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenItemsIsNull_ShouldThrowValidationException()
    {
        _validRequest.Items = null;
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenItemsIsEmpty_ShouldThrowValidationException()
    {
        _validRequest.Items = [];
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenProductCodeIsNull_ShouldThrowValidationException()
    {
        _validRequest.Items = [new OrderItemRequest { ProductCode = null, Quantity = 1 }];
        _validator.ValidateForCreation(_validRequest);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenQuantityIsInvalid_ShouldThrowValidationException(int quantity)
    {
        _validRequest.Items = [new OrderItemRequest { ProductCode = "BURG001", Quantity = quantity }];
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    [ExpectedException(typeof(ValidationException))]
    public void ValidateForCreation_WhenDuplicateProductCodes_ShouldThrowValidationException()
    {
        _validRequest.Items =
        [
            new OrderItemRequest { ProductCode = "BURG001", Quantity = 1 },
        new OrderItemRequest { ProductCode = "BURG001", Quantity = 2 }
        ];
        _validator.ValidateForCreation(_validRequest);
    }
}
