using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class ImportersControllerTests
{
    private Mock<IImporterService> _importerServiceMock = null!;
    private ImportersController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _importerServiceMock = new Mock<IImporterService>();
        _controller = new ImportersController(_importerServiceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [TestMethod]
    public void Get_WhenCalled_ShouldReturnOk()
    {
        _importerServiceMock.Setup(s => s.GetImporters()).Returns([]);

        var result = _controller.GetImporters();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }
}
