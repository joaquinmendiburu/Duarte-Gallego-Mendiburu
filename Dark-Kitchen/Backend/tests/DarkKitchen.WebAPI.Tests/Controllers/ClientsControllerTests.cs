using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.DTOs.Order.Response;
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
public class ClientsControllerTests
{
    private Mock<IUserService> _clientServiceMock = null!;
    private ClientsController _controller = null!;
    private CreateUserRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _clientServiceMock = new Mock<IUserService>();
        _controller = new ClientsController(_clientServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
        _validRequest = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!"
        };
    }

    [TestMethod]
    public async Task Post_WhenValidRequest_ShouldReturnCreated()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var expectedResponse = new UserResponse
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Role = "Client"
        };

        _clientServiceMock
            .Setup(s => s.CreateClient(It.IsAny<CreateUserRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.CreateNewClient(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenCalled_ShouldReturn200WithServiceResult()
    {
        var clientId = Guid.NewGuid();
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = clientId, Role = Roles.Client };
        var expected = new List<ClientOrderSummaryResponse> { new() { Id = Guid.NewGuid() } };

        _clientServiceMock
            .Setup(s => s.GetClientOrders(clientId, It.IsAny<GetClientOrdersRequest>(), clientId))
            .ReturnsAsync(expected);

        var result = await _controller.GetClientOrders(clientId, new GetClientOrdersRequest());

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
        _controller.HttpContext.Items[Item.UserLogged] = new User { Id = currentUserId, Role = Roles.Client };

        _clientServiceMock
            .Setup(s => s.GetClientOrders(It.IsAny<Guid>(), It.IsAny<GetClientOrdersRequest>(), It.IsAny<Guid>()))
            .ReturnsAsync([]);

        await _controller.GetClientOrders(pathId, new GetClientOrdersRequest());

        _clientServiceMock.Verify(
            s => s.GetClientOrders(pathId, It.IsAny<GetClientOrdersRequest>(), currentUserId),
            Times.Once);
    }
}
