using DarkKitchen.Application.DTOs;
using DarkKitchen.Application.Validators;
using DarkKitchen.Domain.Exceptions;
using FluentAssertions;

namespace DarkKitchen.Application.Tests.Clients;

[TestClass]
public class ClientValidatorTests
{
    private ClientValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new ClientValidator();
    }

  [TestMethod]
  public void Validate_WhenFirstNameIsEmpty_ShouldThrowValidationException()
  {
      var request = new CreateClientRequest
      {
          FirstName = "",
          LastName = "Lopez",
          Email = "ana@demo.com",
          CountryCode = "UY",
          Phone = "91234567",
          Password = "Secure@Password1!"
      };

      var ex = Assert.ThrowsException<ValidationException>(() => _validator.Validate(request));

      Assert.AreEqual("firstName", ex.Field);
  }
}