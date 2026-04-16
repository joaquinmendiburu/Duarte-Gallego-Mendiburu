using System.Linq.Expressions;

namespace DarkKitchen.Tests.Services;

[TestClass]
public class ClientServiceTests
{
    private Mock<IRepository<User>> _userRepositoryMock = null!;
    private IClientService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _service = new ClientService(_userRepositoryMock.Object);
    }

    [TestMethod]
    public async Task Create_WhenInfoIsCorrect_ShouldReturnNewClient()
    {
        _userRepositoryMock
            .Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<User, bool>>>()))
            .ReturnsAsync(false);

        var request = new CreateClientRequestDto
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var response = await _service.CreateClientAsync(request);

        Assert.AreEqual(request.FirstName, response.FirstName);
        Assert.AreEqual(request.LastName, response.LastName);
        Assert.AreEqual(request.Email, response.Email);
        Assert.AreEqual(request.CountryCode, response.CountryCode);
        Assert.AreEqual(request.Phone, response.Phone);
    }
}