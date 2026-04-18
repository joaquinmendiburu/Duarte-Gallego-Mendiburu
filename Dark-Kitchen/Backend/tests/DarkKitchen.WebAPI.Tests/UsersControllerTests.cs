using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests;

[TestClass]
public class UsersControllerTests
{
    private Mock<IUserService> _userServiceMock = null!;
    private UsersController _controller = null!;
    private CreateUserRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _userServiceMock = new Mock<IUserService>();
        _controller = new UsersController(_userServiceMock.Object);
        _validRequest = new CreateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = "Admin"
        };
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        var expectedResponse = new UserResponse
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Role = "Admin"
        };

        _userServiceMock
            .Setup(s => s.CreateInternalUser(It.IsAny<CreateUserRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.CreateInternalUser(_validRequest);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }
}