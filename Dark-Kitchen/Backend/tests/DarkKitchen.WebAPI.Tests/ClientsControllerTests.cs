using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.DTOs.Client.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.WebAPI.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests;

[TestClass]
public class ClientsControllerTests
{
    private Mock<IClientService> _clientServiceMock = null!;
    private ClientsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _clientServiceMock = new Mock<IClientService>();
        _controller = new ClientsController(_clientServiceMock.Object);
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

        result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = (CreatedAtActionResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeEquivalentTo(expectedResponse);
    }

    [TestMethod]
    public async Task Post_WhenEmailAlreadyExists_ShouldReturnConflict()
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

        _clientServiceMock
            .Setup(s => s.CreateClient(It.IsAny<CreateClientRequest>()))
            .ThrowsAsync(new EntityAlreadyExistsException("Client", $"Email '{request.Email}'"));

        var result = await _controller.CreateNewClient(request);

        result.Should().BeOfType<ConflictObjectResult>();
        var conflictResult = (ConflictObjectResult)result;
        conflictResult.StatusCode.Should().Be(409);

        var body = conflictResult.Value!;
        body.Should().BeEquivalentTo(new { type = "DUPLICATE_EMAIL", message = "El email ana@demo.com ya está registrado" });
    }
}
