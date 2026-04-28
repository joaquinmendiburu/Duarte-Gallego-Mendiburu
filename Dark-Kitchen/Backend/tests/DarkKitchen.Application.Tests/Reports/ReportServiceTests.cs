using System.Linq.Expressions;
using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Reports;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Reports;

[TestClass]
public class ReportServiceTests
{
    private Mock<IRepository<Order>> _orderRepositoryMock = null!;
    private Mock<IRepository<Product>> _productRepositoryMock = null!;
    private Mock<IReportValidator> _validatorMock = null!;
    private IReportService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IRepository<Order>>();
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _validatorMock = new Mock<IReportValidator>();
        _service = new ReportService(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _validatorMock.Object);
    }

    private void SetupOrders(IEnumerable<Order> orders)
    {
        _orderRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());
    }

    private void SetupProducts(IEnumerable<Product> products)
    {
        _productRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns(
                (Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) =>
                    products.Where(pred.Compile()).ToList());
    }

    [TestMethod]
    public async Task GetTopProducts_WhenInvalidRequest_ShouldThrowValidationException()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        _validatorMock
            .Setup(v => v.ValidateForTopProducts(It.IsAny<TopProductsReportRequest>()))
            .Throws(new ValidationException("dateFrom", "El campo dateFrom es requerido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetTopProducts(request));

        _orderRepositoryMock.Verify(
            r => r.GetAll(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<Expression<Func<Order, object>>[]>()),
            Times.Never);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenNoOrdersInRange_ShouldReturnEmptyList()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        SetupOrders([]);
        SetupProducts([]);

        var result = await _service.GetTopProducts(request);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenOrdersExist_ShouldReturnProductsOrderedByTotalQuantityDescending()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var order = new Order
        {
            CreatedAt = new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc),
            Items =
            [
                new OrderItem { ProductCode = "A", ProductName = "A", Quantity = 5 },
                new OrderItem { ProductCode = "B", ProductName = "B", Quantity = 10 },
                new OrderItem { ProductCode = "C", ProductName = "C", Quantity = 7 },
            ],
        };
        SetupOrders([order]);
        SetupProducts(
        [
            new Product { Id = Guid.NewGuid(), Code = "A", Name = "Product A", IsActive = true },
            new Product { Id = Guid.NewGuid(), Code = "B", Name = "Product B", IsActive = true },
            new Product { Id = Guid.NewGuid(), Code = "C", Name = "Product C", IsActive = true },
        ]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual("B", result[0].Code);
        Assert.AreEqual(10, result[0].TotalQuantity);
        Assert.AreEqual("C", result[1].Code);
        Assert.AreEqual(7, result[1].TotalQuantity);
        Assert.AreEqual("A", result[2].Code);
        Assert.AreEqual(5, result[2].TotalQuantity);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenSameProductInMultipleOrders_ShouldSumQuantities()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var order1 = new Order
        {
            CreatedAt = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "A", Quantity = 3 }],
        };
        var order2 = new Order
        {
            CreatedAt = new DateTime(2026, 2, 10, 12, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "A", Quantity = 4 }],
        };
        var order3 = new Order
        {
            CreatedAt = new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "A", Quantity = 2 }],
        };
        SetupOrders([order1, order2, order3]);
        SetupProducts([new Product { Id = Guid.NewGuid(), Code = "A", Name = "Product A" }]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("A", result[0].Code);
        Assert.AreEqual(9, result[0].TotalQuantity);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenMoreThanFiveProducts_ShouldReturnOnlyTopFive()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var order = new Order
        {
            CreatedAt = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc),
            Items =
            [
                new OrderItem { ProductCode = "A", Quantity = 1 },
                new OrderItem { ProductCode = "B", Quantity = 2 },
                new OrderItem { ProductCode = "C", Quantity = 3 },
                new OrderItem { ProductCode = "D", Quantity = 4 },
                new OrderItem { ProductCode = "E", Quantity = 5 },
                new OrderItem { ProductCode = "F", Quantity = 6 },
                new OrderItem { ProductCode = "G", Quantity = 7 },
            ],
        };
        SetupOrders([order]);
        SetupProducts(
        [
            new Product { Id = Guid.NewGuid(), Code = "A", Name = "A" },
            new Product { Id = Guid.NewGuid(), Code = "B", Name = "B" },
            new Product { Id = Guid.NewGuid(), Code = "C", Name = "C" },
            new Product { Id = Guid.NewGuid(), Code = "D", Name = "D" },
            new Product { Id = Guid.NewGuid(), Code = "E", Name = "E" },
            new Product { Id = Guid.NewGuid(), Code = "F", Name = "F" },
            new Product { Id = Guid.NewGuid(), Code = "G", Name = "G" },
        ]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(5, result.Count);
        Assert.AreEqual("G", result[0].Code);
        Assert.AreEqual("F", result[1].Code);
        Assert.AreEqual("E", result[2].Code);
        Assert.AreEqual("D", result[3].Code);
        Assert.AreEqual("C", result[4].Code);
        Assert.IsFalse(result.Any(r => r.Code == "A"));
        Assert.IsFalse(result.Any(r => r.Code == "B"));
    }

    [TestMethod]
    public async Task GetTopProducts_WhenOrdersInAllStates_ShouldIncludeAllStates()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var orders = new List<Order>
        {
            new()
            {
                Status = OrderStatus.Pending,
                CreatedAt = new DateTime(2026, 1, 5, 12, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { ProductCode = "A", Quantity = 1 }],
            },
            new()
            {
                Status = OrderStatus.Prepared,
                CreatedAt = new DateTime(2026, 1, 6, 12, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { ProductCode = "A", Quantity = 2 }],
            },
            new()
            {
                Status = OrderStatus.Cancelled,
                CreatedAt = new DateTime(2026, 1, 7, 12, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { ProductCode = "A", Quantity = 3 }],
            },
            new()
            {
                Status = OrderStatus.InTransit,
                CreatedAt = new DateTime(2026, 1, 8, 12, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { ProductCode = "A", Quantity = 4 }],
            },
            new()
            {
                Status = OrderStatus.Delivered,
                CreatedAt = new DateTime(2026, 1, 9, 12, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { ProductCode = "A", Quantity = 5 }],
            },
            new()
            {
                Status = OrderStatus.NotDelivered,
                CreatedAt = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc),
                Items = [new OrderItem { ProductCode = "A", Quantity = 6 }],
            },
        };
        SetupOrders(orders);
        SetupProducts([new Product { Id = Guid.NewGuid(), Code = "A", Name = "A" }]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1 + 2 + 3 + 4 + 5 + 6, result[0].TotalQuantity);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenCalled_ShouldUseCurrentProductCatalogForCodeNameAndImages()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var order = new Order
        {
            CreatedAt = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc),
            Items =
            [
                new OrderItem
                {
                    ProductCode = "BURG001",
                    ProductName = "STALE NAME",
                    Quantity = 10,
                },
            ],
        };
        SetupOrders([order]);

        var productId = Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            Code = "BURG001",
            Name = "Combo Burger XL",
            IsActive = true,
            Images =
            [
                new ProductImage { ProductId = productId, Index = 2, FilePath = "second" },
                new ProductImage { ProductId = productId, Index = 1, FilePath = "first" },
            ],
        };
        SetupProducts([product]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(productId, result[0].Id);
        Assert.AreEqual("BURG001", result[0].Code);
        Assert.AreEqual("Combo Burger XL", result[0].Name);
        Assert.AreEqual(10, result[0].TotalQuantity);
        Assert.AreEqual(2, result[0].ImageUrls.Count);
        Assert.AreEqual($"/api/v1/products/{productId}/images/1", result[0].ImageUrls[0]);
        Assert.AreEqual($"/api/v1/products/{productId}/images/2", result[0].ImageUrls[1]);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenOrderOutsideDateRange_ShouldNotIncludeIt()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-02-01", DateTo = "2026-02-28" };
        var inside = new Order
        {
            CreatedAt = new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "INSIDE", Quantity = 5 }],
        };
        var outsideBefore = new Order
        {
            CreatedAt = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "BEFORE", Quantity = 100 }],
        };
        var outsideAfter = new Order
        {
            CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "AFTER", Quantity = 100 }],
        };
        SetupOrders([inside, outsideBefore, outsideAfter]);
        SetupProducts(
        [
            new Product { Id = Guid.NewGuid(), Code = "INSIDE", Name = "Inside" },
            new Product { Id = Guid.NewGuid(), Code = "BEFORE", Name = "Before" },
            new Product { Id = Guid.NewGuid(), Code = "AFTER", Name = "After" },
        ]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("INSIDE", result[0].Code);
        Assert.AreEqual(5, result[0].TotalQuantity);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenOrderOnDateRangeBoundary_ShouldIncludeIt()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-15", DateTo = "2026-01-15" };
        var startBoundary = new Order
        {
            CreatedAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "A", Quantity = 1 }],
        };
        var endBoundary = new Order
        {
            CreatedAt = new DateTime(2026, 1, 15, 23, 59, 59, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "A", Quantity = 2 }],
        };
        SetupOrders([startBoundary, endBoundary]);
        SetupProducts([new Product { Id = Guid.NewGuid(), Code = "A", Name = "A" }]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(3, result[0].TotalQuantity);
    }

    [TestMethod]
    public async Task GetTopProducts_WhenProductCodeNoLongerInCatalog_ShouldSkipRow()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var order = new Order
        {
            CreatedAt = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc),
            Items =
            [
                new OrderItem { ProductCode = "EXISTING", Quantity = 5 },
                new OrderItem { ProductCode = "DELETED", Quantity = 100 },
            ],
        };
        SetupOrders([order]);
        SetupProducts([new Product { Id = Guid.NewGuid(), Code = "EXISTING", Name = "Existing" }]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("EXISTING", result[0].Code);
        Assert.IsFalse(result.Any(r => r.Code == "DELETED"));
    }

    [TestMethod]
    public async Task GetTopProducts_WhenProductIsInactive_ShouldStillIncludeIt()
    {
        var request = new TopProductsReportRequest { DateFrom = "2026-01-01", DateTo = "2026-03-31" };
        var order = new Order
        {
            CreatedAt = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc),
            Items = [new OrderItem { ProductCode = "INACTIVE", Quantity = 7 }],
        };
        SetupOrders([order]);
        var inactiveProduct = new Product
        {
            Id = Guid.NewGuid(),
            Code = "INACTIVE",
            Name = "Inactive Product",
            IsActive = false,
        };
        SetupProducts([inactiveProduct]);

        var result = await _service.GetTopProducts(request);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("INACTIVE", result[0].Code);
        Assert.AreEqual("Inactive Product", result[0].Name);
        Assert.AreEqual(7, result[0].TotalQuantity);
    }
}
