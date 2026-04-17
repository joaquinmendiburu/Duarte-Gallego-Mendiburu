using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.DTOs.Client.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests;

[TestClass]
public class ClientsControllerTests
{
    private Mock<IClientService> _clientServiceMock = null!;
    private ClientsController _controller = null!;
    private CreateClientRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _clientServiceMock = new Mock<IClientService>();
        _controller = new ClientsController(_clientServiceMock.Object);
        _validRequest = new CreateClientRequest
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
        var request = new CreateClientRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var expectedResponse = new ClientResponse
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Role = "Client"
        };

        _clientServiceMock
            .Setup(s => s.CreateClient(It.IsAny<CreateClientRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.CreateNewClient(request);

        Assert.IsInstanceOfType(result, typeof(CreatedAtActionResult));
        var created = (CreatedAtActionResult)result;
        Assert.AreEqual(201, created.StatusCode);
        Assert.AreEqual(expectedResponse, created.Value);
    }

    [TestMethod]
    public async Task Post_WhenEmailAlreadyExists_ShouldReturnConflict()
    {
        _clientServiceMock
            .Setup(s => s.CreateClient(It.IsAny<CreateClientRequest>()))
            .ThrowsAsync(new EntityAlreadyExistsException("Client", $"Email '{_validRequest.Email}'"));

        var result = await _controller.CreateNewClient(_validRequest);

        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
        Assert.AreEqual(409, ((ConflictObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenValidationFails_ShouldReturnBadRequest()
    {
        _clientServiceMock
            .Setup(s => s.CreateClient(It.IsAny<CreateClientRequest>()))
            .ThrowsAsync(new ValidationException("firstName", "El campo firstName es requerido"));

        var result = await _controller.CreateNewClient(_validRequest);

        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        Assert.AreEqual(400, ((BadRequestObjectResult)result).StatusCode);
    }

    [TestMethod]
    public async Task Post_WhenUnexpectedError_ShouldReturnInternalServerError()
    {
        _clientServiceMock
            .Setup(s => s.CreateClient(It.IsAny<CreateClientRequest>()))
            .ThrowsAsync(new Exception("error inesperado"));

        var result = await _controller.CreateNewClient(_validRequest);

        Assert.IsInstanceOfType(result, typeof(ObjectResult));
        Assert.AreEqual(500, ((ObjectResult)result).StatusCode);
    }
}
