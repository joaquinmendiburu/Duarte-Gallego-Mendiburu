using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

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

    [TestMethod]
    public async Task Post_WhenValidationFails_ShouldReturnBadRequest()
    {
        _userServiceMock
            .Setup(s => s.CreateInternalUser(It.IsAny<CreateUserRequest>()))
            .ThrowsAsync(new ValidationException("role", "El campo role debe ser 'Admin' o 'Dispatcher'"));

        var result = await _controller.CreateInternalUser(_validRequest);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        var badRequest = (BadRequestObjectResult)result;
        Assert.AreEqual(400, badRequest.StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenEmailAlreadyExists_ShouldReturnConflict()
    {
        _userServiceMock
            .Setup(s => s.CreateInternalUser(It.IsAny<CreateUserRequest>()))
            .ThrowsAsync(new EntityAlreadyExistsException("User", "Email 'carlos@demo.com'"));

        var result = await _controller.CreateInternalUser(_validRequest);

        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        var conflict = (ConflictObjectResult)result;
        Assert.AreEqual(409, conflict.StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        _userServiceMock
            .Setup(s => s.CreateInternalUser(It.IsAny<CreateUserRequest>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.CreateInternalUser(_validRequest);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        var serverError = (ObjectResult)result;
        Assert.AreEqual(500, serverError.StatusCode);
    }

    [TestMethod]
    public async Task Get_WhenNoPredicate_ShouldReturnOk()
    {
        _ = _userServiceMock
            .Setup(static s => s.GetAllUsers(null, null, null))
            .ReturnsAsync([]);

        var result = await _controller.GetAllUsers();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        Assert.AreEqual(200, ((OkObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Get_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        _userServiceMock
            .Setup(s => s.GetAllUsers(null, null, null))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.GetAllUsers();

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenRoleFilterProvided_ShouldPassToService()
    {
        _userServiceMock
            .Setup(s => s.GetAllUsers(new[] { "Admin" }, null, null))
            .ReturnsAsync([]);

        var result = await _controller.GetAllUsers(["Admin"], null, null);

        _userServiceMock.Verify(s => s.GetAllUsers(new[] { "Admin" }, null, null), Times.Once);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetAllUsers_WhenNameFiltersProvided_ShouldPassToService()
    {
        _userServiceMock
            .Setup(s => s.GetAllUsers(null, "Carlos", "Gomez"))
            .ReturnsAsync([]);

        var result = await _controller.GetAllUsers(null, "Carlos", "Gomez");

        _userServiceMock.Verify(s => s.GetAllUsers(null, "Carlos", "Gomez"), Times.Once);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Patch_WhenValidRequest_ShouldReturnOk()
    {
        var id = Guid.NewGuid();
        var request = new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        };
        var expectedResponse = new UserResponse
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com"
        };

        _userServiceMock
            .Setup(s => s.UpdateUser(id, request))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.UpdateUser(id, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Patch_WhenUserNotFound_ShouldReturnNotFound()
    {
        var id = Guid.NewGuid();
        var request = new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        };

        _userServiceMock
            .Setup(s => s.UpdateUser(id, request))
            .ThrowsAsync(new EntityNotFoundException($"User with Id '{id}' not found"));

        var result = await _controller.UpdateUser(id, request);

        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
        Assert.AreEqual(404, ((NotFoundObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenValidationFails_ShouldReturnBadRequest()
    {
        var id = Guid.NewGuid();
        var request = new UpdateUserRequest
        {
            FirstName = string.Empty,
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        };

        _userServiceMock
            .Setup(s => s.UpdateUser(id, request))
            .ThrowsAsync(new ValidationException("firstName", "El campo firstName es requerido"));

        var result = await _controller.UpdateUser(id, request);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        Assert.AreEqual(400, ((BadRequestObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenEmailAlreadyExists_ShouldReturnConflict()
    {
        var id = Guid.NewGuid();
        var request = new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        };

        _userServiceMock
            .Setup(s => s.UpdateUser(id, request))
            .ThrowsAsync(new EntityAlreadyExistsException("User", "Email 'carlos@demo.com'"));

        var result = await _controller.UpdateUser(id, request);

        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        Assert.AreEqual(409, ((ConflictObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Patch_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        var id = Guid.NewGuid();
        var request = new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        };

        _userServiceMock
            .Setup(s => s.UpdateUser(id, request))
            .ThrowsAsync(new Exception("Unexpected error"));

        var result = await _controller.UpdateUser(id, request);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Delete_WhenValidRequest_ShouldReturnNoContent()
    {
        var id = Guid.NewGuid();

        _userServiceMock
            .Setup(s => s.DeleteUser(id))
            .Returns(Task.CompletedTask);

        var result = await _controller.DeleteUser(id);

        Assert.IsInstanceOfType<NoContentResult>(result);
        Assert.AreEqual(204, ((NoContentResult)result).StatusCode);
        _userServiceMock.Verify(s => s.DeleteUser(id), Times.Once);
    }
}
