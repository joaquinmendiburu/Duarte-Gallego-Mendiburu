using DarkKitchen.Infrastructure.Storage;

namespace DarkKitchen.Infrastructure.Tests;

[TestClass]
public class FileSystemImageStorageTests
{
    private string _basePath = null!;
    private FileSystemImageStorage _storage = null!;

    [TestInitialize]
    public void Setup()
    {
        _basePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        _storage = new FileSystemImageStorage(_basePath);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_basePath))
        {
            Directory.Delete(_basePath, recursive: true);
        }
    }

    [TestMethod]
    public async Task SaveAsync_WhenValidStream_ShouldSaveFileAndReturnPath()
    {
        var productId = Guid.NewGuid();
        var content = new MemoryStream("imagen"u8.ToArray());

        var result = await _storage.SaveAsync(productId, 1, content);

        Assert.IsFalse(string.IsNullOrWhiteSpace(result));
        Assert.IsTrue(result.Contains(productId.ToString()));
    }

    [TestMethod]
    public async Task GetAsync_WhenFileExists_ShouldReturnFileBytes()
    {
        var productId = Guid.NewGuid();
        var expectedBytes = "imagen"u8.ToArray();
        await _storage.SaveAsync(productId, 1, new MemoryStream(expectedBytes));

        var result = await _storage.GetAsync($"products/{productId}/1.jpg");

        CollectionAssert.AreEqual(expectedBytes, result);
    }

    [TestMethod]
    public async Task DeleteAllAsync_WhenProductHasImages_ShouldDeleteDirectory()
    {
        var productId = Guid.NewGuid();
        await _storage.SaveAsync(productId, 1, new MemoryStream("imagen"u8.ToArray()));

        await _storage.DeleteAllAsync(productId);

        var directory = Path.Combine(_basePath, "products", productId.ToString());
        Assert.IsFalse(Directory.Exists(directory));
    }

    [TestMethod]
    public async Task DeleteAllAsync_WhenProductDoesNotExist_ShouldNotThrow()
    {
        var productId = Guid.NewGuid();

        await _storage.DeleteAllAsync(productId);
    }
}
