using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Plugins.Runtime.Importers;

namespace DarkKitchen.Plugins.Runtime.Tests.Importers;

[TestClass]
public class ProductImporterManagerTests
{
    private string _tempDir = null!;
    private ProductImporterManager _manager = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
        _manager = new ProductImporterManager(_tempDir);
    }

    [TestCleanup]
    public void Cleanup()
    {
        try
        {
            Directory.Delete(_tempDir, recursive: true);
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    [TestMethod]
    public void GetImporters_WhenDirectoryIsEmpty_ShouldReturnEmptyList()
    {
        var loader = new ProductImporterManager(_tempDir);

        var result = loader.GetImporters();

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetImporters_WhenDllHasImporter_ShouldReturnItsInfo()
    {
        var sampleDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DarkKitchen.SampleImporter.dll");
        File.Copy(sampleDll, Path.Combine(_tempDir, "DarkKitchen.SampleImporter.dll"));
        var loader = new ProductImporterManager(_tempDir);

        var result = loader.GetImporters().ToList();

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("DarkKitchen.SampleImporter.dll", result[0].DllName);
        Assert.AreEqual("Sample Importer", result[0].Name);
        Assert.AreEqual("Imports products from a JSON file", result[0].Description);
    }

    [TestMethod]
    public void GetImporters_WhenDllHasNoValidImporters_ShouldNotBeIncluded()
    {
        var noImporterDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DarkKitchen.NoImporterPlugin.dll");
        File.Copy(noImporterDll, Path.Combine(_tempDir, "DarkKitchen.NoImporterPlugin.dll"));
        var loader = new ProductImporterManager(_tempDir);

        var result = loader.GetImporters().ToList();

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public async Task ExecuteImportsAsync_WhenImporterNotFound_ShouldThrowEntityNotFoundException()
    {
        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _manager.ExecuteImportsAsync("Unknown.dll", Stream.Null, []));
    }

    [TestMethod]
    public async Task ExecuteImportsAsync_WhenDllHasNoValidImporter_ShouldThrowEntityNotFoundException()
    {
        var noImporterDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DarkKitchen.NoImporterPlugin.dll");
        File.Copy(noImporterDll, Path.Combine(_tempDir, "DarkKitchen.NoImporterPlugin.dll"));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _manager.ExecuteImportsAsync("DarkKitchen.NoImporterPlugin.dll", Stream.Null, []));
    }

    [TestMethod]
    public async Task ExecuteImportsAsync_WhenImporterFound_ShouldReturnImportedData()
    {
        var sampleDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DarkKitchen.SampleImporter.dll");
        File.Copy(sampleDll, Path.Combine(_tempDir, "DarkKitchen.SampleImporter.dll"));

        var json = """[{"Code":"P001","Name":"Product 1","Description":"Desc","ProductLine":"Line A","Category":"Cat A","Price":100}]""";
        using var dataFile = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));

        var result = await _manager.ExecuteImportsAsync("DarkKitchen.SampleImporter.dll", dataFile, []);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("P001", result.First().Code);
    }

    [TestMethod]
    public async Task ExecuteImportsAsync_WhenImporterNameContainsPathTraversal_ShouldThrowEntityNotFoundException()
    {
        var outsidePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.dll");
        var sourceDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DarkKitchen.SampleImporter.dll");
        File.Copy(sourceDll, outsidePath);

        try
        {
            await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
                () => _manager.ExecuteImportsAsync(outsidePath, Stream.Null, []));
        }
        finally
        {
            File.Delete(outsidePath);
        }
    }
}
