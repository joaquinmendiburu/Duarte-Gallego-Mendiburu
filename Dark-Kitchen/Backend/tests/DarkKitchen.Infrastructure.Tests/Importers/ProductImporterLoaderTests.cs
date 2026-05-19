using DarkKitchen.Infrastructure.Importers;

namespace DarkKitchen.Infrastructure.Tests.Importers;

[TestClass]
public class ProductImporterLoaderTests
{
    private string _tempDir = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
    }

    [TestCleanup]
    public void Cleanup()
    {
        Directory.Delete(_tempDir, recursive: true);
    }

    [TestMethod]
    public void GetImporters_WhenDirectoryIsEmpty_ShouldReturnEmptyList()
    {
        var loader = new ProductImporterLoader(_tempDir);

        var result = loader.GetImporters();

        Assert.AreEqual(0, result.Count());
    }
}
