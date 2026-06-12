using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.Services.Users;
using DarkKitchen.Domain.Exceptions;

namespace DarkKitchen.Application.Tests.Users;

[TestClass]
public class UserValidatorTests
{
    private UserValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new UserValidator();
    }

    [TestMethod]
    public void Validate_WhenFirstNameIsEmpty_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = string.Empty,
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("firstName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenLastNameIsEmpty_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = string.Empty,
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("lastName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenLastNameIsTooShort_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lo",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("lastName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenLastNameIsTooLong_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = new string('A', 26),
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("lastName", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEmailIsEmpty_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = string.Empty,
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("email", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenEmailIsInvalidFormat_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "not-an-email",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("email", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCountryCodeIsEmpty_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = string.Empty,
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("countryCode", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCountryCodeIsNotTwoUppercaseLetters_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "uy",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("countryCode", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCountryCodeIsNotValidISO_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "XX",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("countryCode", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPhoneIsEmpty_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = string.Empty,
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("phone", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPhoneHasNonDigits_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "9123-456",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("phone", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCountryIsUYAndPhoneIsNot9Digits_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "09570007",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("phone", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCountryIsUYAndPhoneDoesNotStartWith09_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "912345678",
            Password = "Secure@Password1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("phone", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPasswordIsEmpty_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = string.Empty
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPasswordIsTooShort_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Short@1!"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPasswordIsTooLong_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = new string('A', 26) + "@1a"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [DataTestMethod]
    [DataRow("secure@password1!")]
    [DataRow("SECURE@PASSWORD1!")]
    [DataRow("Secure@Password!!")]
    [DataRow("SecurePassword1A")]
    public void Validate_WhenPasswordLacksComplexity_ShouldThrowValidationException(string password)
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = password
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));
        Assert.AreEqual("password", ex.Field);
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("Client")]
    [DataRow("invalid")]
    public void Validate_WhenRoleIsNotAdminOrDispatcher_ShouldThrowValidationException(string role)
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = role
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForInternalUserCreation(request));

        Assert.AreEqual("role", ex.Field);
    }

    [TestMethod]
    public void ValidateForUserUpdate_WhenAllFieldsValid_ShouldNotThrow()
    {
        var request = new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!"
        };

        _validator.ValidateForUserUpdate(request);
    }

    [TestMethod]
    public void ValidateForUserUpdate_WhenAllFieldsNull_ShouldThrowValidationException()
    {
        var request = new UpdateUserRequest();

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUserUpdate(request));
        Assert.AreEqual("request", ex.Field);
    }

    [DataTestMethod]
    [DataRow(null, "Go", null, null, null, null)] // lastName muy corto
    [DataRow(null, null, "no-es-un-email", null, null, null)] // email inválido
    [DataRow(null, null, null, "XX", null, null)] // countryCode inválido
    [DataRow(null, null, null, "AR", "abc", null)] // phone formato inválido
    [DataRow(null, null, null, "UY", "09570007", null)] // phone UY longitud incorrecta
    [DataRow(null, null, null, null, "095700075", null)] // phone sin countryCode
    [DataRow(null, null, null, null, null, "Corta@1")] // password muy corta
    [DataRow(null, null, null, null, null, "sinmayusculanisimbolo123")] // password sin complejidad
    public void ValidateForUserUpdate_WhenFieldProvidedWithInvalidFormat_ShouldThrowValidationException(
    string? firstName, string? lastName, string? email,
    string? countryCode, string? phone, string? password)
    {
        var request = new UpdateUserRequest
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            CountryCode = countryCode,
            Phone = phone,
            Password = password
        };

        Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUserUpdate(request));
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsAscendingNumericSequence_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@1234"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsDescendingNumericSequence_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@4321"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsSequenceStartingAtZero_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@0123"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [DataTestMethod]
    [DataRow("SecurePassword@6789")]
    [DataRow("SecurePassword@9876")]
    [DataRow("SecurePassword@3210")]
    public void ValidateForClientCreation_WhenPasswordContainsOtherNumericSequences_ShouldThrowValidationException(string password)
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = password
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForClientCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void ValidateForUserCreation_WhenPasswordContainsAscendingNumericSequence_ShouldThrowValidationException()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@1234",
            Role = "Admin"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForInternalUserCreation(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void ValidateForUserUpdate_WhenPasswordContainsAscendingNumericSequence_ShouldThrowValidationException()
    {
        var request = new UpdateUserRequest
        {
            Password = "SecurePassword@1234"
        };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUserUpdate(request));

        Assert.AreEqual("password", ex.Field);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsNonConsecutiveDigits_ShouldNotThrow()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@1357"
        };

        _validator.ValidateForClientCreation(request);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsShuffledDigits_ShouldNotThrow()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@1324"
        };

        _validator.ValidateForClientCreation(request);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsRepeatedDigits_ShouldNotThrow()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@1111"
        };

        _validator.ValidateForClientCreation(request);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsInterruptedSequence_ShouldNotThrow()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@12a34"
        };

        _validator.ValidateForClientCreation(request);
    }

    [TestMethod]
    public void ValidateForClientCreation_WhenPasswordContainsOnlyThreeDigitSequence_ShouldNotThrow()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "SecurePassword@123Z"
        };

        _validator.ValidateForClientCreation(request);
    }

    [DataTestMethod]
    [DataRow("Admin")]
    [DataRow("Dispatcher")]
    public void ValidateForInternalUserCreation_WhenRoleIsValid_ShouldNotThrow(string role)
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = role
        };

        _validator.ValidateForInternalUserCreation(request);
    }
}
