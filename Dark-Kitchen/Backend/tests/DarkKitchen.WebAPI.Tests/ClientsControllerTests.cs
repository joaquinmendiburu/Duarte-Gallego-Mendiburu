using Moq;

namespace DarkKitchen.Tests.Controllers;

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
            Id = Guid.NewGuid(),
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Role = "Client"
        };

        _clientServiceMock
            .Setup(s => s.CreateClientAsync(It.IsAny<CreateClientRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.Post(request);

        result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = (CreatedAtActionResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeEquivalentTo(expectedResponse);
    }
}