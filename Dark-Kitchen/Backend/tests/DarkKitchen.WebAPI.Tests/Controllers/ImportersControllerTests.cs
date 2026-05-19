using DarkKitchen.Application.DTOs.Importer.Response;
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

    [TestMethod]
    public void Get_WhenCalled_ShouldReturnImportersList()
    {
        var importers = new List<ImporterResponse>
        {
            new() { DllName = "myimporter.dll", Name = "My Importer", Description = "My Importer Description" }
        };
        _importerServiceMock.Setup(s => s.GetImporters()).Returns(importers);

        var result = (OkObjectResult)_controller.GetImporters();

        CollectionAssert.AreEqual(importers, (List<ImporterResponse>)result.Value!);
    }
}
