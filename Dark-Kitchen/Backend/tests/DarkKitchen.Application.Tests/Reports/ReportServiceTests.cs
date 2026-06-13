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
    private Mock<IRepository<User>> _userRepositoryMock = null!;
    private Mock<IReportValidator> _validatorMock = null!;
    private IReportService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IRepository<Order>>();
        _productRepositoryMock = new Mock<IRepository<Product>>();
        _userRepositoryMock = new Mock<IRepository<User>>();
        _validatorMock = new Mock<IReportValidator>();
        _service = new ReportService(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _userRepositoryMock.Object,
            _validatorMock.Object);
    }

    private void SetupOrders(IEnumerable<Order> orders)
    {
        var list = orders.ToList();

        _orderRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Order, bool>>>(),
                It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    pred is null ? list : list.Where(pred.Compile()).ToList());
    }

    private void SetupProducts(IEnumerable<Product> products)
    {
        var list = products.ToList();

        _productRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Expression<Func<Product, object>>[]>()))
            .Returns(
                (Expression<Func<Product, bool>> pred, Expression<Func<Product, object>>[] _) =>
                    pred is null ? list : list.Where(pred.Compile()).ToList());
    }

    private void SetupUsers(IEnumerable<User> users)
    {
        var list = users.ToList();

        _userRepositoryMock
            .Setup(r => r.GetAll(
                It.IsAny<Expression<Func<User, bool>>>(),
                It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns(
                (Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) =>
                    pred is null ? list : list.Where(pred.Compile()).ToList());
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
        var imageId1 = Guid.NewGuid();
        var imageId2 = Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            Code = "BURG001",
            Name = "Combo Burger XL",
            IsActive = true,
            Images =
            [
                new ProductImage { Id = imageId2, ProductId = productId, Index = 2, FilePath = "second" },
                new ProductImage { Id = imageId1, ProductId = productId, Index = 1, FilePath = "first" },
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
        Assert.AreEqual($"/api/v1/product-images/{imageId1}", result[0].ImageUrls[0]);
        Assert.AreEqual($"/api/v1/product-images/{imageId2}", result[0].ImageUrls[1]);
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

    [TestMethod]
    public async Task GetSales_WhenInvalidRequest_ShouldThrowValidationException()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "2026-02-28" };
        _validatorMock
            .Setup(v => v.ValidateForSales(It.IsAny<SalesReportRequest>()))
            .Throws(new ValidationException("dateFrom", "El campo dateFrom es requerido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetSales(request));

        _orderRepositoryMock.Verify(
            r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()),
            Times.Never);
    }

    [TestMethod]
    public async Task GetSales_WhenNoOrders_ShouldReturnEmptyPeriodsAndZeroGrandTotal()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "2026-12-31" };
        SetupOrders([]);

        var result = await _service.GetSales(request);

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Periods.Count);
        Assert.AreEqual(0m, result.GrandTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenNoDateRange_ShouldReturnAllHistory()
    {
        var request = new SalesReportRequest { DateFrom = null, DateTo = null };
        var order = new Order
        {
            ClientId = Guid.NewGuid(),
            CreatedAt = new DateTime(2024, 3, 1, 12, 0, 0, DateTimeKind.Utc),
            Total = 100m,
        };
        SetupOrders([order]);
        SetupUsers(
        [
            new User
            {
                Id = order.ClientId,
                FirstName = "Ana",
                LastName = "Lopez",
            },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(1, result.Periods.Count);
        Assert.AreEqual(2024, result.Periods[0].Year);
        Assert.AreEqual(3, result.Periods[0].Month);
        Assert.AreEqual(100m, result.GrandTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenDateRangeProvided_ShouldFilterOrders()
    {
        var request = new SalesReportRequest { DateFrom = "2026-02-01", DateTo = "2026-02-28" };
        var inside = new Order
        {
            ClientId = Guid.NewGuid(),
            CreatedAt = new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc),
            Total = 50m,
        };
        var outsideBefore = new Order
        {
            ClientId = Guid.NewGuid(),
            CreatedAt = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc),
            Total = 999m,
        };
        var outsideAfter = new Order
        {
            ClientId = Guid.NewGuid(),
            CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            Total = 999m,
        };
        SetupOrders([inside, outsideBefore, outsideAfter]);
        SetupUsers(
        [
            new User { Id = inside.ClientId, FirstName = "A", LastName = "B" },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(50m, result.GrandTotal);
        Assert.AreEqual(2026, result.Periods[0].Year);
        Assert.AreEqual(2, result.Periods[0].Month);
    }

    [TestMethod]
    public async Task GetSales_WhenOrdersInAllStates_ShouldIncludeAllStates()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "2026-01-31" };
        var clientId = Guid.NewGuid();
        var orders = Enum.GetValues<OrderStatus>()
            .Select((status, i) => new Order
            {
                ClientId = clientId,
                Status = status,
                CreatedAt = new DateTime(2026, 1, i + 1, 12, 0, 0, DateTimeKind.Utc),
                Total = i + 1m,
            })
            .ToList();
        SetupOrders(orders);
        SetupUsers([new User { Id = clientId, FirstName = "X", LastName = "Y" }]);

        var result = await _service.GetSales(request);

        var expectedGrand = Enumerable.Range(1, Enum.GetValues<OrderStatus>().Length).Sum(v => (decimal)v);
        Assert.AreEqual(expectedGrand, result.GrandTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldGroupByYearAndMonth()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "2026-12-31" };
        var c1 = Guid.NewGuid();
        var c2 = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = c1,
                CreatedAt = new DateTime(2026, 1, 10, 12, 0, 0, DateTimeKind.Utc),
                Total = 10m,
            },
            new Order
            {
                ClientId = c2,
                CreatedAt = new DateTime(2026, 2, 5, 12, 0, 0, DateTimeKind.Utc),
                Total = 20m,
            },
        ]);
        SetupUsers(
        [
            new User { Id = c1, FirstName = "A", LastName = "A" },
            new User { Id = c2, FirstName = "B", LastName = "B" },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(2, result.Periods.Count);
        Assert.AreEqual((2026, 1), (result.Periods[0].Year, result.Periods[0].Month));
        Assert.AreEqual((2026, 2), (result.Periods[1].Year, result.Periods[1].Month));
        Assert.AreEqual(30m, result.GrandTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldGroupByClientWithinPeriodAndSumTotals()
    {
        var request = new SalesReportRequest { DateFrom = "2026-06-01", DateTo = "2026-06-30" };
        var clientId = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = clientId,
                CreatedAt = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc),
                Total = 100m,
            },
            new Order
            {
                ClientId = clientId,
                CreatedAt = new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc),
                Total = 50m,
            },
        ]);
        SetupUsers([new User { Id = clientId, FirstName = "M", LastName = "N" }]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(1, result.Periods.Count);
        var period = result.Periods[0];
        Assert.AreEqual(150m, period.PeriodTotal);
        Assert.AreEqual(1, period.Clients.Count);
        Assert.AreEqual(150m, period.Clients[0].TotalAmount);
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldComputePeriodTotalAsSumOfClientTotals()
    {
        var request = new SalesReportRequest { DateFrom = "2026-06-01", DateTo = "2026-06-30" };
        var clientA = Guid.NewGuid();
        var clientB = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = clientA,
                CreatedAt = new DateTime(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 100m,
            },
            new Order
            {
                ClientId = clientB,
                CreatedAt = new DateTime(2026, 6, 2, 12, 0, 0, DateTimeKind.Utc),
                Total = 200m,
            },
            new Order
            {
                ClientId = clientB,
                CreatedAt = new DateTime(2026, 6, 3, 12, 0, 0, DateTimeKind.Utc),
                Total = 50m,
            },
        ]);
        SetupUsers(
        [
            new User { Id = clientA, FirstName = "A", LastName = "A" },
            new User { Id = clientB, FirstName = "B", LastName = "B" },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(350m, result.Periods[0].PeriodTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldComputeGrandTotalAsSumOfPeriodTotals()
    {
        var request = new SalesReportRequest { DateFrom = "2026-01-01", DateTo = "2026-12-31" };
        var clientJan = Guid.NewGuid();
        var clientFeb = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = clientJan,
                CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 10m,
            },
            new Order
            {
                ClientId = clientFeb,
                CreatedAt = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 20m,
            },
        ]);
        SetupUsers(
        [
            new User { Id = clientJan, FirstName = "P", LastName = "Q" },
            new User { Id = clientFeb, FirstName = "R", LastName = "S" },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(30m, result.GrandTotal);
        CollectionAssert.AreEqual(
            result.Periods.Select(p => p.PeriodTotal).ToList(),
            result.Periods.Select(p => p.Clients.Sum(c => c.TotalAmount)).ToList());
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldResolveClientNameFromCurrentUserData()
    {
        var request = new SalesReportRequest();
        var clientId = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = clientId,
                CreatedAt = new DateTime(2025, 1, 10, 12, 0, 0, DateTimeKind.Utc),
                Total = 1m,
            },
        ]);
        SetupUsers([
            new User
            {
                Id = clientId,
                FirstName = "Juan",
                LastName = "Perez",
            },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual("Juan Perez", result.Periods[0].Clients[0].ClientName);
    }

    [TestMethod]
    public async Task GetSales_WhenClientHasNoMatchingUser_ShouldReturnEmptyClientNameAndKeepTotals()
    {
        var request = new SalesReportRequest();
        var orphanClientId = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = orphanClientId,
                CreatedAt = new DateTime(2025, 5, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 99m,
            },
        ]);
        SetupUsers([]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(1, result.Periods.Count);
        Assert.AreEqual(1, result.Periods[0].Clients.Count);
        Assert.AreEqual(orphanClientId, result.Periods[0].Clients[0].ClientId);
        Assert.AreEqual(string.Empty, result.Periods[0].Clients[0].ClientName);
        Assert.AreEqual(99m, result.Periods[0].Clients[0].TotalAmount);
        Assert.AreEqual(99m, result.GrandTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenClientIsSoftDeleted_ShouldStillIncludeCurrentNameAndTotals()
    {
        var request = new SalesReportRequest();
        var clientId = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = clientId,
                CreatedAt = new DateTime(2025, 7, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 42m,
            },
        ]);
        SetupUsers(
        [
            new User
            {
                Id = clientId,
                FirstName = "Soft",
                LastName = "Deleted",
                IsDeleted = true,
            },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(1, result.Periods[0].Clients.Count);
        Assert.AreEqual("Soft Deleted", result.Periods[0].Clients[0].ClientName);
        Assert.AreEqual(42m, result.Periods[0].Clients[0].TotalAmount);
        Assert.AreEqual(42m, result.GrandTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldOrderPeriodsAscendingByYearThenMonth()
    {
        var request = new SalesReportRequest { DateFrom = "2026-03-01", DateTo = "2026-04-30" };
        var cMarch = Guid.NewGuid();
        var cApril = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = cApril,
                CreatedAt = new DateTime(2026, 4, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 400m,
            },
            new Order
            {
                ClientId = cMarch,
                CreatedAt = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 300m,
            },
        ]);
        SetupUsers(
        [
            new User { Id = cMarch, FirstName = "M", LastName = "M" },
            new User { Id = cApril, FirstName = "A", LastName = "A" },
        ]);

        var result = await _service.GetSales(request);

        Assert.AreEqual(2, result.Periods.Count);
        Assert.AreEqual((2026, 3), (result.Periods[0].Year, result.Periods[0].Month));
        Assert.AreEqual((2026, 4), (result.Periods[1].Year, result.Periods[1].Month));
        Assert.AreEqual(300m, result.Periods[0].PeriodTotal);
        Assert.AreEqual(400m, result.Periods[1].PeriodTotal);
    }

    [TestMethod]
    public async Task GetSales_WhenCalled_ShouldOrderClientsWithinPeriodDeterministically()
    {
        var request = new SalesReportRequest { DateFrom = "2026-05-01", DateTo = "2026-05-31" };
        var cHighLowName = Guid.NewGuid();
        var cHighHighName = Guid.NewGuid();
        var cLow = Guid.NewGuid();
        SetupOrders(
        [
            new Order
            {
                ClientId = cLow,
                CreatedAt = new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc),
                Total = 10m,
            },
            new Order
            {
                ClientId = cHighLowName,
                CreatedAt = new DateTime(2026, 5, 2, 12, 0, 0, DateTimeKind.Utc),
                Total = 100m,
            },
            new Order
            {
                ClientId = cHighHighName,
                CreatedAt = new DateTime(2026, 5, 3, 12, 0, 0, DateTimeKind.Utc),
                Total = 100m,
            },
        ]);
        SetupUsers(
        [
            new User { Id = cHighLowName, FirstName = "Aa", LastName = "Zz" },
            new User { Id = cHighHighName, FirstName = "Bb", LastName = "Zz" },
            new User { Id = cLow, FirstName = "Z", LastName = "Z" },
        ]);

        var result = await _service.GetSales(request);

        var clients = result.Periods[0].Clients.Select(c => c.ClientName).ToList();
        CollectionAssert.AreEqual(new[] { "Bb Zz", "Aa Zz", "Z Z" }, clients);
    }
}
