using DarkKitchen.Application.DTOs.Report.Request;
using DarkKitchen.Application.DTOs.Report.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.WebAPI.Tests.Controllers;

[TestClass]
public class ReportsControllerTests
{
    private Mock<IReportService> _reportServiceMock = null!;
    private ReportsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _reportServiceMock = new Mock<IReportService>();
        _controller = new ReportsController(_reportServiceMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
    }

    [TestMethod]
    public async Task GetTopProducts_WhenValidRequest_ShouldReturnOkWithServiceResult()
    {
        var request = new TopProductsReportRequest
        {
            DateFrom = "2026-01-01",
            DateTo = "2026-03-31",
        };
        var expectedResponse = new List<TopProductReportItemResponse>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Code = "BURG001",
                Name = "Combo Burger XL",
                TotalQuantity = 150,
                ImageUrls =
                [
                    "/api/v1/product-images/some-image-id-1",
                    "/api/v1/product-images/some-image-id-2",
                ],
            },
        };

        _reportServiceMock
            .Setup(s => s.GetTopProducts(It.IsAny<TopProductsReportRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.GetTopProducts(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
        _reportServiceMock.Verify(
            s => s.GetTopProducts(It.Is<TopProductsReportRequest>(r =>
                r.DateFrom == "2026-01-01" && r.DateTo == "2026-03-31")),
            Times.Once);
    }

    [TestMethod]
    public async Task GetSales_WhenValidRequest_ShouldReturnOkWithServiceResult()
    {
        var request = new SalesReportRequest
        {
            DateFrom = "2026-01-01",
            DateTo = "2026-02-28",
        };
        var clientId = Guid.NewGuid();
        var expectedResponse = new SalesReportResponse
        {
            Periods =
            [
                new SalesReportPeriodResponse
                {
                    Year = 2026,
                    Month = 1,
                    Clients =
                    [
                        new SalesReportClientResponse
                        {
                            ClientId = clientId,
                            ClientName = "Juan Perez",
                            TotalAmount = 5000.00m,
                        },
                    ],
                    PeriodTotal = 5000.00m,
                },
            ],
            GrandTotal = 5000.00m,
        };

        _reportServiceMock
            .Setup(s => s.GetSales(It.IsAny<SalesReportRequest>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.GetSales(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var ok = (OkObjectResult)result;
        Assert.AreEqual(200, ok.StatusCode);
        Assert.AreEqual(expectedResponse, ok.Value);
        _reportServiceMock.Verify(
            s => s.GetSales(It.Is<SalesReportRequest>(r =>
                r.DateFrom == "2026-01-01" && r.DateTo == "2026-02-28")),
            Times.Once);
    }
}
