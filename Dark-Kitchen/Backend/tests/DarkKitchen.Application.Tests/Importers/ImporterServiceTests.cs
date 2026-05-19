using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Importers;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Importers;

[TestClass]
public class ImporterServiceTests
{
    private Mock<IProductImporterLoader> _loaderMock = null!;
    private IImporterService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _loaderMock = new Mock<IProductImporterLoader>();
        _service = new ImporterService(_loaderMock.Object);
    }

    [TestMethod]
    public void GetImporters_WhenCalled_ShouldCallLoader()
    {
        _loaderMock.Setup(l => l.GetImporters()).Returns(new List<Importer>());

        _service.GetImporters();

        _loaderMock.Verify(l => l.GetImporters(), Times.Once);
    }

    [TestMethod]
    public void GetImporters_WhenCalled_ShouldReturnMappedResponse()
    {
        var importer = new Importer("myimporter.dll", "My Importer", "My Importer Description");
        _loaderMock.Setup(l => l.GetImporters()).Returns([importer]);

        var result = _service.GetImporters().ToList();

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(importer.DllName, result[0].DllName);
        Assert.AreEqual(importer.Name, result[0].Name);
        Assert.AreEqual(importer.Description, result[0].Description);
    }
}
