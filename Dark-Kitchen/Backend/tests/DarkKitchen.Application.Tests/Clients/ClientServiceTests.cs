using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.Client.Request;
using DarkKitchen.Application.DTOs.Client.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Clients;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Clients;

[TestClass]
public class ClientServiceTests
{
    private Mock<IRepository<Client>> _clientRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IClientValidator> _validatorMock = null!;
    private IClientService _service = null!;
    private CreateClientRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _clientRepositoryMock = new Mock<IRepository<Client>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IClientValidator>();
        _service = new ClientService(_clientRepositoryMock.Object, _mapperMock.Object, _validatorMock.Object);

        _clientRepositoryMock
            .Setup(r => r.Add(It.IsAny<Client>()))
            .Returns((Client client) => client);

        _validRequest = new CreateClientRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };
    }

    [TestMethod]
    public async Task Create_WhenInfoIsCorrect_ShouldReturnNewClient()
    {
        _clientRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Client, bool>>>()))
            .Returns(false);

        var request = new CreateClientRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        _mapperMock
            .Setup(m => m.Map<ClientResponse>(It.IsAny<Client>()))
            .Returns((Client client) => new ClientResponse
            {
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                CountryCode = client.CountryCode,
                Phone = client.Phone,
                Role = client.Role.ToString()
            });

        var response = await _service.CreateClient(request);

        Assert.AreEqual(request.FirstName, response.FirstName);
        Assert.AreEqual(request.LastName, response.LastName);
        Assert.AreEqual(request.Email, response.Email);
        Assert.AreEqual(request.CountryCode, response.CountryCode);
        Assert.AreEqual(request.Phone, response.Phone);

        _clientRepositoryMock.Verify(r => r.Add(It.IsAny<Client>()), Times.Once);
    }

    [TestMethod]
    public async Task Create_WhenInfoIsCorrect_ShouldAssignRoleClient()
    {
        _mapperMock
            .Setup(m => m.Map<ClientResponse>(It.IsAny<Client>()))
            .Returns((Client client) => new ClientResponse
            {
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                CountryCode = client.CountryCode,
                Phone = client.Phone,
                Role = client.Role.ToString()
            });

        var request = _validRequest;

        var response = await _service.CreateClient(request);

        Assert.AreEqual("Client", response.Role);
    }

    [TestMethod]
    public async Task Create_WhenEmailAlreadyExists_ShouldThrowException()
    {
        _clientRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<Client, bool>>>()))
            .Returns(true);

        var request = _validRequest;

        var exception = await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.CreateClient(request));

        Assert.AreEqual(
            $"Client with Email '{request.Email}' already exists",
            exception.Message);
    }

    [TestMethod]
    public async Task Create_WhenFirstNameIsEmpty_ShouldThrowValidationException()
    {
        var validatorMock = new Mock<IClientValidator>();
        _ = validatorMock
            .Setup(v => v.ValidateForCreation(It.IsAny<CreateClientRequest>()))
            .Throws(new ValidationException("firstName", "El campo firstName es requerido"));

        var service = new ClientService(
            _clientRepositoryMock.Object,
            _mapperMock.Object,
            validatorMock.Object);

        var request = new CreateClientRequest
        {
            FirstName = string.Empty,
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var exception = await Assert.ThrowsExceptionAsync<ValidationException>(
            () => service.CreateClient(request));

        Assert.AreEqual("firstName", exception.Field);

        _clientRepositoryMock.Verify(r => r.Add(It.IsAny<Client>()), Times.Never);
    }

    [TestMethod]
    public async Task Create_WhenAdded_ShouldReturnEntityFromRepository()
    {
        var repositoryClient = new Client();
        var expectedResponse = new ClientResponse { Id = repositoryClient.Id };

        _clientRepositoryMock
            .Setup(r => r.Add(It.IsAny<Client>()))
            .Returns(repositoryClient);

        _mapperMock
            .Setup(m => m.Map<ClientResponse>(repositoryClient))
            .Returns(expectedResponse);

        var response = await _service.CreateClient(_validRequest);

        Assert.AreEqual(repositoryClient.Id, response.Id);
    }
}
