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
}
