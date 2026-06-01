using DarkKitchen.Application.DTOs.Product.Request;
using DarkKitchen.Application.Services.Products;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Shared;

namespace DarkKitchen.Application.Tests.Products;

[TestClass]
public class ProductValidatorTests
{
    private ProductValidator _validator = null!;
    private CreateProductRequest _validRequest = null!;
    private UpdateProductRequest _validUpdateRequest = null!;
    private ImportedProductData _validImportData = null!;

    [TestInitialize]
    public void Setup()
    {
        _validator = new ProductValidator();

        _validRequest = new CreateProductRequest
        {
            Code = "BURG1",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true
        };

        _validUpdateRequest = new UpdateProductRequest
        {
            Code = "BURG1",
            Name = "Combo Burger XL",
            Description = "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine = "Combo burgers",
            Category = "Parrilla",
            Price = 490.00m,
            IsActive = true
        };

        _validImportData = new ImportedProductData(
            Code: "BURG1",
            Name: "Combo Burger XL",
            Description: "Hamburguesa doble con papas fritas y bebida a elección",
            ProductLine: "Combo burgers",
            Category: "Parrilla",
            Price: 490.00m
        )
        {
            ImageFileNames = ["img1.jpg"]
        };
    }

    [TestMethod]
    public void Validate_WhenCodeIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { Code = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCodeIsTooShort_ShouldThrowValidationException()
    {
        var request = _validRequest with { Code = "BUR" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCodeIsTooLong_ShouldThrowValidationException()
    {
        var request = _validRequest with { Code = "BURG001BURG001BURG001X" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCodeIsNotAlphanumeric_ShouldThrowValidationException()
    {
        var request = _validRequest with { Code = "BURG@01" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenNameIsTooShort_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = "Burger" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenNameIsTooLong_ShouldThrowValidationException()
    {
        var request = _validRequest with { Name = new string('A', 51) };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDescriptionIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { Description = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDescriptionIsTooShort_ShouldThrowValidationException()
    {
        var request = _validRequest with { Description = "Muy corta" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenDescriptionIsTooLong_ShouldThrowValidationException()
    {
        var request = _validRequest with { Description = new string('A', 501) };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenProductLineIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { ProductLine = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("productLine", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenCategoryIsEmpty_ShouldThrowValidationException()
    {
        var request = _validRequest with { Category = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("category", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPriceIsZero_ShouldThrowValidationException()
    {
        var request = _validRequest with { Price = 0m };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("price", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenPriceIsNegative_ShouldThrowValidationException()
    {
        var request = _validRequest with { Price = -1m };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForCreation(request));

        Assert.AreEqual("price", ex.Field);
    }

    [TestMethod]
    public void Validate_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForCreation(_validRequest);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenCodeIsEmpty_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Code = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenCodeIsTooShort_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Code = "BUR" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenCodeIsTooLong_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Code = "BURG001BURG001BURG001X" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenCodeIsNotAlphanumeric_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Code = "BURG@01" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Name = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenNameIsTooShort_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Name = "Burger" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenNameIsTooLong_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Name = new string('A', 51) };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenDescriptionIsEmpty_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Description = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenDescriptionIsTooShort_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Description = "Muy corta" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenDescriptionIsTooLong_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Description = new string('A', 501) };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenProductLineIsEmpty_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { ProductLine = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("productLine", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenCategoryIsEmpty_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Category = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("category", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenPriceIsZero_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Price = 0m };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("price", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenPriceIsNegative_ShouldThrowValidationException()
    {
        var request = _validUpdateRequest with { Price = -1m };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForUpdate(request));

        Assert.AreEqual("price", ex.Field);
    }

    [TestMethod]
    public void ValidateForUpdate_WhenValidRequest_ShouldNotThrow()
    {
        _validator.ValidateForUpdate(_validUpdateRequest);
    }

    [TestMethod]
    public void ValidateForImport_WhenCodeIsEmpty_ShouldThrowValidationException()
    {
        var data = _validImportData with { Code = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenCodeIsTooShort_ShouldThrowValidationException()
    {
        var data = _validImportData with { Code = "BUR" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenCodeIsTooLong_ShouldThrowValidationException()
    {
        var data = _validImportData with { Code = "BURG001BURG001BURG001X" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenCodeIsNotAlphanumeric_ShouldThrowValidationException()
    {
        var data = _validImportData with { Code = "BURG@01" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("code", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenNameIsEmpty_ShouldThrowValidationException()
    {
        var data = _validImportData with { Name = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenNameIsTooShort_ShouldThrowValidationException()
    {
        var data = _validImportData with { Name = "Burger" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenNameIsTooLong_ShouldThrowValidationException()
    {
        var data = _validImportData with { Name = new string('A', 51) };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("name", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenDescriptionIsEmpty_ShouldThrowValidationException()
    {
        var data = _validImportData with { Description = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenDescriptionIsTooShort_ShouldThrowValidationException()
    {
        var data = _validImportData with { Description = "Muy corta" };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenDescriptionIsTooLong_ShouldThrowValidationException()
    {
        var data = _validImportData with { Description = new string('A', 501) };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("description", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenProductLineIsEmpty_ShouldThrowValidationException()
    {
        var data = _validImportData with { ProductLine = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("productLine", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenCategoryIsEmpty_ShouldThrowValidationException()
    {
        var data = _validImportData with { Category = string.Empty };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("category", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenPriceIsZero_ShouldThrowValidationException()
    {
        var data = _validImportData with { Price = 0m };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("price", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenPriceIsNegative_ShouldThrowValidationException()
    {
        var data = _validImportData with { Price = -1m };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("price", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenImagesIsEmpty_ShouldThrowValidationException()
    {
        var data = _validImportData with { ImageFileNames = [] };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("images", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenImagesExceedsThree_ShouldThrowValidationException()
    {
        var data = _validImportData with { ImageFileNames = ["img1.jpg", "img2.jpg", "img3.jpg", "img4.jpg"] };

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(data, new Dictionary<string, Stream>()));

        Assert.AreEqual("images", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenImageFilenameNotFoundInDictionary_ShouldThrowValidationException()
    {
        var images = new Dictionary<string, Stream>();

        var ex = Assert.ThrowsException<ValidationException>(() => _validator.ValidateForImport(_validImportData, images));

        Assert.AreEqual("images", ex.Field);
    }

    [TestMethod]
    public void ValidateForImport_WhenValidData_ShouldNotThrow()
    {
        var images = new Dictionary<string, Stream> { ["img1.jpg"] = Stream.Null };
        _validator.ValidateForImport(_validImportData, images);
    }
}
