using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;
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
public class UsersControllerTests
{
    private Mock<IUserService> _userServiceMock = null!;
    private UsersController _controller = null!;
    private ClientsController _clientController = null!;
    private CreateUserRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _userServiceMock = new Mock<IUserService>();
        _controller = new UsersController(_userServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
        _clientController = new ClientsController(_userServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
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
    public async Task Get_WhenNoPredicate_ShouldReturnOk()
    {
        _ = _userServiceMock
            .Setup(s => s.GetAllUsers(It.IsAny<GetUsersRequest>()))
            .ReturnsAsync([]);

        var result = await _controller.GetAllUsers(new GetUsersRequest());

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        Assert.AreEqual(200, ((OkObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenRoleFilterProvided_ShouldPassToService()
    {
        _userServiceMock
            .Setup(s => s.GetAllUsers(It.IsAny<GetUsersRequest>()))
            .ReturnsAsync([]);

        var result = await _controller.GetAllUsers(new GetUsersRequest { Roles = ["Admin"] });

        _userServiceMock.Verify(
            s => s.GetAllUsers(It.Is<GetUsersRequest>(r => r.Roles!.Contains("Admin"))),
            Times.Once);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task GetAllUsers_WhenNameFiltersProvided_ShouldPassToService()
    {
        _userServiceMock
            .Setup(s => s.GetAllUsers(It.IsAny<GetUsersRequest>()))
            .ReturnsAsync([]);

        var result = await _controller.GetAllUsers(new GetUsersRequest { FirstName = "Carlos", LastName = "Gomez" });

        _userServiceMock.Verify(
            s => s.GetAllUsers(It.Is<GetUsersRequest>(r => r.FirstName == "Carlos" && r.LastName == "Gomez")),
            Times.Once);
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Patch_WhenValidRequest_ShouldReturnOk()
    {
        var id = Guid.NewGuid();
        var currentUser = new User { Id = Guid.NewGuid() };
        _controller.HttpContext.Items[Item.UserLogged] = currentUser;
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
            .Setup(s => s.UpdateUser(id, request, currentUser.Id))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.UpdateUser(id, request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
    }

    [TestMethod]
    public async Task Delete_WhenValidRequest_ShouldReturnNoContent()
    {
        var id = Guid.NewGuid();
        var currentUser = new User { Id = Guid.NewGuid() };
        _controller.HttpContext.Items[Item.UserLogged] = currentUser;

        _userServiceMock
            .Setup(s => s.DeleteUser(id, currentUser.Id))
            .Returns(Task.CompletedTask);

        var result = await _controller.DeleteUser(id);

        Assert.IsInstanceOfType<NoContentResult>(result);
        Assert.AreEqual(204, ((NoContentResult)result).StatusCode);
        _userServiceMock.Verify(s => s.DeleteUser(id, currentUser.Id), Times.Once);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenCalled_ShouldReturn200WithServiceResult()
    {
        var clientId = Guid.NewGuid();
        _clientController.HttpContext.Items[Item.UserLogged] = new User { Id = clientId, Role = Roles.Client };
        var expected = new List<ClientOrderSummaryResponse> { new() { Id = Guid.NewGuid() } };

        _userServiceMock
            .Setup(s => s.GetClientOrders(clientId, It.IsAny<GetClientOrdersRequest>(), clientId))
            .ReturnsAsync(expected);

        var result = await _clientController.GetClientOrders(clientId, new GetClientOrdersRequest());

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expected, ok.Value);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenCalled_ShouldPassPathIdAndCurrentUserIdToService()
    {
        var pathId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        _clientController.HttpContext.Items[Item.UserLogged] = new User { Id = currentUserId, Role = Roles.Client };

        _userServiceMock
            .Setup(s => s.GetClientOrders(It.IsAny<Guid>(), It.IsAny<GetClientOrdersRequest>(), It.IsAny<Guid>()))
            .ReturnsAsync([]);

        await _clientController.GetClientOrders(pathId, new GetClientOrdersRequest());

        _userServiceMock.Verify(
            s => s.GetClientOrders(pathId, It.IsAny<GetClientOrdersRequest>(), currentUserId),
            Times.Once);
    }
}
