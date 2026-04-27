using DarkKitchen.Domain.Exceptions.Entities;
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
        if(Directory.Exists(_basePath))
        {
            Directory.Delete(_basePath, recursive: true);
        }
    }

    [TestMethod]
    public async Task Save_WhenValidStream_ShouldSaveFileAndReturnPath()
    {
        var productId = Guid.NewGuid();
        var content = new MemoryStream("imagen"u8.ToArray());

        var result = await _storage.Save(productId, 1, content);

        Assert.IsFalse(string.IsNullOrWhiteSpace(result));
        Assert.IsTrue(result.Contains(productId.ToString()));
    }

    [TestMethod]
    public async Task Get_WhenFileExists_ShouldReturnFileBytes()
    {
        var productId = Guid.NewGuid();
        var expectedBytes = "imagen"u8.ToArray();
        await _storage.Save(productId, 1, new MemoryStream(expectedBytes));

        var result = await _storage.Get($"products/{productId}/1.jpg");

        CollectionAssert.AreEqual(expectedBytes, result);
    }

    [TestMethod]
    public async Task DeleteAll_WhenProductHasImages_ShouldDeleteDirectory()
    {
        var productId = Guid.NewGuid();
        await _storage.Save(productId, 1, new MemoryStream("imagen"u8.ToArray()));

        await _storage.DeleteAll(productId);

        var directory = Path.Combine(_basePath, "products", productId.ToString());
        Assert.IsFalse(Directory.Exists(directory));
    }

    [TestMethod]
    public async Task DeleteAll_WhenProductDoesNotExist_ShouldNotThrow()
    {
        var productId = Guid.NewGuid();

        await _storage.DeleteAll(productId);
    }

    [TestMethod]
    public async Task Get_WhenFileDoesNotExist_ShouldThrowEntityNotFoundException()
    {
        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _storage.Get("products/nonexistent-id/1.jpg"));
    }

    [TestMethod]
    public async Task Get_WhenFileDoesNotExistButDirectoryExists_ShouldThrowEntityNotFoundException()
    {
        var productId = Guid.NewGuid();

        await _storage.Save(productId, 1, new MemoryStream("imagen"u8.ToArray()));

        var existingFilePath = Path.Combine(_basePath, "products", productId.ToString(), "1.jpg");
        File.Delete(existingFilePath);

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() =>
            _storage.Get($"products/{productId}/1.jpg"));
    }
}
